using System.Collections.Generic;
using BoomBa.Bomb;
using BoomBa.Core;
using BoomBa.Data;
using UnityEngine;

namespace BoomBa.Grid
{
    public class ConveyorTileAnimator : MonoBehaviour
    {
        private SpriteRenderer _renderer;
        private Sprite[] _frames;
        private float _frameTimer;
        private int _frameIndex;
        private Vector3 _baseScale;

        public void Initialize(Sprite[] frames)
        {
            _renderer = GetComponent<SpriteRenderer>();
            _frames = frames;
            _baseScale = transform.localScale;
            _frameTimer = 0f;
            _frameIndex = 0;
            if (_renderer != null && _frames != null && _frames.Length > 0)
                _renderer.sprite = _frames[0];
        }

        private void Update()
        {
            if (_renderer == null || _frames == null || _frames.Length == 0) return;
            if (_frames.Length == 1)
            {
                float pulse = 1f + 0.025f * Mathf.Sin(Time.time * 10f);
                transform.localScale = _baseScale * pulse;
                return;
            }
            _frameTimer += Time.deltaTime;
            if (_frameTimer < 0.1f) return;
            _frameTimer -= 0.1f;
            _frameIndex = (_frameIndex + 1) % _frames.Length;
            _renderer.sprite = _frames[_frameIndex];
        }
    }

    public enum CellType
    {
        Empty = 0,
        HardWall = 1,
        SoftObstacle = 2,
        Water = 3,
        Grass = 4,
        Caltrops = 5,
        Pits = 6,
        ConveyorLeft = 7,
        ConveyorRight = 8,
        ConveyorUp = 9,
        ConveyorDown = 10
    }

    public class GridManager : MonoBehaviour
    {
        public static GridManager Instance { get; private set; }

        [Header("JSON Map Mode (Original BoomBa 13x13 / 11x11 Inner)")]
        public bool useJsonMap = true;
        public int mapId = 1;
        public TextAsset overrideMapJson;
        public MapThemeCatalog themeCatalog;

        [Header("Board Dimensions")]
        public int width = 13;
        public int height = 13;
        public float cellSize = 1f;

        [Header("Procedural Fallback Generation")]
        [Range(0f, 1f)] public float softObstacleDensity = 0.56f;
        [Range(0f, 1f)] public float powerUpDropChance = 0.42f;
        public int randomSeed = 0;

        [Header("Fallback APK Map Backdrop & Border")]
        public Sprite mapFrameSprite;
        public Sprite sideDecorLeftSprite;
        public Sprite sideDecorRightSprite;

        [Header("Fallback APK Tile Sprites")]
        public Sprite grassLightSprite;
        public Sprite grassDarkSprite;
        public Sprite hardWallSprite;
        public Sprite hardPillarSprite;
        public Sprite softBushSprite1;
        public Sprite softBushSprite2;
        public Sprite caltropsSprite;
        public Sprite pitSprite;

        [Header("Power-Up Drops")]
        public PowerUpPickup powerUpPrefab;
        public PowerUpData[] powerUpTable;

        private CellType[,] _cells;
        private GameObject[,] _obstacleObjects;
        private readonly Dictionary<Vector2Int, Bomb.Bomb> _activeBombs = new Dictionary<Vector2Int, Bomb.Bomb>();
        private readonly Dictionary<Vector2Int, Bomb.Bomb> _bombLandingReservations = new Dictionary<Vector2Int, Bomb.Bomb>();
        private readonly Dictionary<Vector2Int, int> _dangerCounts = new Dictionary<Vector2Int, int>();
        private readonly List<PowerUpPickup> _activePickups = new List<PowerUpPickup>();
        private readonly List<Vector2Int> _spawnCells = new List<Vector2Int>();
        private readonly List<Vector2Int> _suddenDeathSpiral = new List<Vector2Int>();
        private int _suddenDeathIndex;
        public Vector2Int LastSuddenDeathCell { get; private set; }
        public int TopologyVersion { get; private set; }

        private Transform _groundContainer;
        private Transform _obstacleContainer;
        private Vector2 _originOffset;

        public string CurrentBackground { get; private set; } = "Grass";
        public float CurrentMatchTime { get; private set; } = 180f;
        public int CurrentMapTime { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            if (useJsonMap)
            {
                if (GameSessionConfig.UseSessionInBattle)
                {
                    if (GameSessionConfig.SelectedWarClanGateId > 0)
                    {
                        var maps = BoomBa.UI.MapSelectPanelController.FeaturedMaps;
                        mapId = maps[(GameSessionConfig.SelectedWarClanGateId - 1) % maps.Length].mapId;
                    }
                    else
                    {
                        mapId = GameSessionConfig.SelectedMapId;
                    }
                }
                if (!LoadMapById(mapId, overrideMapJson))
                {
                    GenerateProceduralBoard();
                }
            }
            else
            {
                GenerateProceduralBoard();
            }
            BuildSuddenDeathSpiral();
        }

        public bool LoadMapById(int id, TextAsset overrideAsset = null)
        {
            MapJsonData data = MapJsonLoader.LoadById(id, overrideAsset);
            if (data == null || data.row <= 0 || data.col <= 0)
            {
                Debug.LogWarning($"[GridManager] Falling back to procedural board (map_{id}.json missing or invalid).");
                return false;
            }

            mapId = id;
            // In original JSON: row = width (X), col = height (Y)
            width = data.row;
            height = data.col;
            CurrentBackground = string.IsNullOrEmpty(data.background) ? "Grass" : data.background;
            CurrentMapTime = Mathf.RoundToInt(data.time);
            CurrentMatchTime = data.time > 0f ? data.time : 180f;
            _originOffset = new Vector2(-(width - 1) * 0.5f * cellSize, -(height - 1) * 0.5f * cellSize);

            ClearExistingBoard();

            _cells = new CellType[width, height];
            _obstacleObjects = new GameObject[width, height];
            _spawnCells.Clear();

            _groundContainer = new GameObject("GroundTiles").transform;
            _groundContainer.SetParent(transform, false);

            _obstacleContainer = new GameObject("Obstacles").transform;
            _obstacleContainer.SetParent(transform, false);

            // Apply theme backdrop & camera background color
            MapThemeCatalog.ThemeEntry theme = themeCatalog != null ? themeCatalog.GetTheme(CurrentBackground) : null;
            ApplyCameraColor(CurrentBackground);
            SpawnThemeBackdrop(theme);

            // MAP_FIX_01: Render floor obj_item layer (Background_* sprites, 32,758 tiles across 265/267 maps)
            if (data.obj_item != null && theme != null)
            {
                for (int i = 0; i < data.obj_item.Length; i++)
                {
                    MapObjItemJson o = data.obj_item[i];
                    if (o == null) continue;
                    int gx = Mathf.RoundToInt(o.posX / 0.55f);
                    int gy = (height - 1) - Mathf.RoundToInt(-o.posY / 0.55f);
                    if (gx < 0 || gx >= width || gy < 0 || gy >= height) continue;
                    Sprite floorSp = theme.GetTile("Background", o.imgId);
                    if (floorSp != null)
                    {
                        CreateTileObject(
                            $"Floor_{o.imgId}_{gx}_{gy}", floorSp, GridToWorld(new Vector2Int(gx, gy)),
                            "Ground", -5, _groundContainer, addCollider: false, addYSort: false);
                    }
                }
            }

            // Populate boxes from JSON (convert top-left origin posY -> Unity Y-up)
            if (data.box != null)
            {
                for (int i = 0; i < data.box.Length; i++)
                {
                    MapBoxJson b = data.box[i];
                    if (b == null) continue;
                    int x = b.posX;
                    int y = (height - 1) - b.posY;
                    if (x < 0 || x >= width || y < 0 || y >= height) continue;

                    CellType cellType = MapJsonTypeToCellType(b.type);
                    _cells[x, y] = cellType;
                    Vector3 worldPos = GridToWorld(new Vector2Int(x, y));

                    if (cellType == CellType.HardWall)
                    {
                        // imgId == 0: invisible border collider (border already drawn on bgr.png)
                        if (b.imgId == 0)
                        {
                            _obstacleObjects[x, y] = CreateColliderOnly($"BorderWall_{x}_{y}", worldPos, _obstacleContainer);
                        }
                        else
                        {
                            Sprite sp = (theme != null ? theme.GetTile("Stone", b.imgId) : null)
                                ?? hardWallSprite
                                ?? GetOrCreateFallbackSquareSprite();
                            _obstacleObjects[x, y] = CreateTileObject(
                                $"Stone_{b.imgId}_{x}_{y}", sp, worldPos, "Characters", 0, _obstacleContainer,
                                addCollider: true, addYSort: true);
                        }
                    }
                    else if (cellType == CellType.SoftObstacle)
                    {
                        Sprite sp = (theme != null ? theme.GetTile("Wood", b.imgId) : null)
                            ?? softBushSprite1
                            ?? GetOrCreateFallbackSquareSprite();
                        _obstacleObjects[x, y] = CreateTileObject(
                            $"Wood_{b.imgId}_{x}_{y}", sp, worldPos, "Characters", 0, _obstacleContainer,
                            addCollider: true, addYSort: true);
                    }
                    else if (cellType == CellType.Water)
                    {
                        bool hasFloorArt = data.obj_item != null && data.obj_item.Length > 0;
                        if (hasFloorArt)
                        {
                            _obstacleObjects[x, y] = CreateColliderOnly($"Water_{x}_{y}", worldPos, _obstacleContainer);
                        }
                        else
                        {
                            var waterGo = CreateTileObject(
                                $"Water_{x}_{y}", GetOrCreateFallbackSquareSprite(), worldPos, "Ground", 1, _groundContainer,
                                addCollider: true, addYSort: false);
                            var sr = waterGo.GetComponent<SpriteRenderer>();
                            if (sr != null) sr.color = new Color(0.12f, 0.50f, 0.85f, 0.45f);
                            _obstacleObjects[x, y] = waterGo;
                        }
                    }
                    else if (cellType == CellType.Grass)
                    {
                        Sprite gSp = softBushSprite1 != null ? softBushSprite1
                            : (theme != null ? theme.GetTile("Wood", 1) : null)
                            ?? GetOrCreateFallbackSquareSprite();
                        var grassGo = CreateTileObject(
                            $"Grass_{x}_{y}", gSp, worldPos, "Characters", 600, _obstacleContainer,
                            addCollider: false, addYSort: false);
                        var sr = grassGo.GetComponent<SpriteRenderer>();
                        if (sr != null) sr.color = new Color(0.424f, 0.890f, 0.400f, 0.78f); // #6CE366
                    }
                    else if (cellType == CellType.Caltrops)
                    {
                        Sprite cSp = (themeCatalog != null && themeCatalog.caltropsSprite != null)
                            ? themeCatalog.caltropsSprite
                            : (caltropsSprite != null ? caltropsSprite : GetOrCreateFallbackSquareSprite());
                        var caltGo = CreateTileObject(
                            $"Caltrops_{x}_{y}", cSp, worldPos, "Ground", 3, _groundContainer,
                            addCollider: false, addYSort: false);
                        caltGo.transform.localScale = Vector3.one;
                        var sr = caltGo.GetComponent<SpriteRenderer>();
                        if (sr != null) sr.color = Color.white;
                    }
                    else if (cellType == CellType.Pits)
                    {
                        Sprite pSp = (themeCatalog != null && themeCatalog.pitSprite != null)
                            ? themeCatalog.pitSprite
                            : (pitSprite != null ? pitSprite : GetOrCreateFallbackSquareSprite());
                        var pitGo = CreateTileObject(
                            $"Pits_{x}_{y}", pSp, worldPos, "Ground", 2, _groundContainer,
                            addCollider: false, addYSort: false);
                        pitGo.transform.localScale = Vector3.one;
                        var sr = pitGo.GetComponent<SpriteRenderer>();
                        if (sr != null) sr.color = Color.white;
                    }
                    else if (IsConveyor(cellType))
                    {
                        Sprite convSp = themeCatalog != null ? themeCatalog.conveyorSprite : null;
                        if (convSp == null) convSp = GetOrCreateFallbackSquareSprite();
                        var convGo = CreateTileObject(
                            $"Conveyor_{cellType}_{x}_{y}", convSp, worldPos, "Ground", 2, _groundContainer,
                            addCollider: false, addYSort: false);
                        convGo.transform.rotation = Quaternion.Euler(0f, 0f, GetConveyorAngle(cellType));
                        if (convSp != null && convSp.rect.width >= 55f && convSp.rect.height >= 55f)
                        {
                            Rect frameRect = convSp.rect;
                            Texture2D texture = convSp.texture;
                            var frames = new Sprite[5];
                            for (int frame = 0; frame < frames.Length; frame++)
                            {
                                Rect rect = new Rect(frame * 55f, frameRect.y, 55f, 55f);
                                frames[frame] = Sprite.Create(texture, rect, new Vector2(0.5f, 0.5f), 55f);
                            }
                            convGo.AddComponent<ConveyorTileAnimator>().Initialize(frames);
                        }
                        else if (convSp != null)
                        {
                            convGo.AddComponent<ConveyorTileAnimator>().Initialize(new[] { convSp });
                        }
                        if (themeCatalog == null || themeCatalog.conveyorSprite == null)
                        {
                            var sr = convGo.GetComponent<SpriteRenderer>();
                            if (sr != null) sr.color = new Color(0.35f, 0.72f, 0.95f, 0.75f);
                        }
                    }
                }
            }

            // MAP_FIX_02: Guarantee perimeter border colliders on all 48 edge cells
            for (int x = 0; x < width; x++)
            {
                EnsurePerimeterWall(x, 0);
                EnsurePerimeterWall(x, height - 1);
            }
            for (int y = 1; y < height - 1; y++)
            {
                EnsurePerimeterWall(0, y);
                EnsurePerimeterWall(width - 1, y);
            }

            // MAP_FIX_01: Parse spawn cells with Safe Spawn Validation (BFS to nearest Empty cell)
            var usedSpawns = new HashSet<Vector2Int>();
            if (data.player_pos != null)
            {
                for (int i = 0; i < data.player_pos.Length; i++)
                {
                    var p = data.player_pos[i];
                    if (p == null) continue;
                    int sx = Mathf.Clamp(p.x, 1, width - 2);
                    int sy = Mathf.Clamp((height - 1) - p.y, 1, height - 2);
                    Vector2Int safeCell = FindNearestSafeSpawnCell(new Vector2Int(sx, sy), usedSpawns);
                    usedSpawns.Add(safeCell);
                    _spawnCells.Add(safeCell);
                }
            }

            if (_spawnCells.Count < 2)
            {
                Vector2Int[] fallbackCorners =
                {
                    new Vector2Int(1, 1),
                    new Vector2Int(width - 2, height - 2),
                    new Vector2Int(1, height - 2),
                    new Vector2Int(width - 2, 1)
                };
                for (int i = 0; i < fallbackCorners.Length && _spawnCells.Count < 2; i++)
                {
                    Vector2Int safeCell = FindNearestSafeSpawnCell(fallbackCorners[i], usedSpawns);
                    if (usedSpawns.Add(safeCell))
                        _spawnCells.Add(safeCell);
                }
            }

            // MAP_FIX_02: Spawn pre-placed data.items[] (map_1: 8 items, map_2: 4 items)
            if (data.items != null && data.items.Length > 0 && powerUpPrefab != null && powerUpTable != null && powerUpTable.Length > 0)
            {
                for (int i = 0; i < data.items.Length; i++)
                {
                    var it = data.items[i];
                    if (it == null) continue;
                    int ix = it.posX;
                    int iy = (height - 1) - it.posY;
                    if (ix < 0 || ix >= width || iy < 0 || iy >= height) continue;
                    var pData = ResolvePowerUpByOriginalId(it.itemId);
                    if (pData == null) continue;
                    var cell = new Vector2Int(ix, iy);
                    var pickup = Instantiate(powerUpPrefab, GridToWorld(cell), Quaternion.identity);
                    pickup.Initialize(pData, cell);
                    _activePickups.Add(pickup);
                }
            }

            Debug.Log($"[GridManager] Loaded map_{id}.json ({CurrentBackground}, {width}x{height}, spawns={_spawnCells.Count})");
            return true;
        }

        private PowerUpData ResolvePowerUpByOriginalId(int itemId)
        {
            if (powerUpTable == null || powerUpTable.Length == 0) return null;

            PowerUpType targetType;
            switch (itemId)
            {
                case 1: targetType = PowerUpType.ExtraBomb; break;
                case 2: targetType = PowerUpType.ExtraFire; break;
                case 3: targetType = PowerUpType.ExtraSpeed; break;
                case 4: targetType = PowerUpType.Shield; break;
                case 5: targetType = PowerUpType.Gloves; break;
                case 7: targetType = PowerUpType.MaxPower; break;
                case 8: targetType = PowerUpType.MaxSpeed; break;
                case 9: targetType = PowerUpType.PushBomb; break;
                case 13: targetType = PowerUpType.Superman; break;
                case 42: targetType = PowerUpType.MaxBomb; break;
                default: targetType = PowerUpType.Heal; break;
            }

            for (int i = 0; i < powerUpTable.Length; i++)
            {
                if (powerUpTable[i] != null && powerUpTable[i].type == targetType)
                    return powerUpTable[i];
            }

            if (targetType == PowerUpType.Heal)
            {
                for (int i = 0; i < powerUpTable.Length; i++)
                {
                    if (powerUpTable[i] != null && powerUpTable[i].type == PowerUpType.ExtraBomb)
                        return powerUpTable[i];
                }
            }

            return powerUpTable[0];
        }

        private void EnsurePerimeterWall(int x, int y)
        {
            if (_cells[x, y] == CellType.HardWall || _cells[x, y] == CellType.Water) return;
            if (_obstacleObjects[x, y] != null)
            {
                if (Application.isPlaying) Destroy(_obstacleObjects[x, y]);
                else DestroyImmediate(_obstacleObjects[x, y]);
                _obstacleObjects[x, y] = null;
            }
            _cells[x, y] = CellType.HardWall;
            _obstacleObjects[x, y] = CreateColliderOnly(
                $"AutoBorderWall_{x}_{y}", GridToWorld(new Vector2Int(x, y)), _obstacleContainer);
        }

        private Vector2Int FindNearestSafeSpawnCell(Vector2Int start, HashSet<Vector2Int> used)
        {
            var visited = new HashSet<Vector2Int>();
            var queue = new Queue<Vector2Int>();
            Vector2Int clampedStart = new Vector2Int(Mathf.Clamp(start.x, 1, width - 2), Mathf.Clamp(start.y, 1, height - 2));
            queue.Enqueue(clampedStart);
            visited.Add(clampedStart);

            Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
            while (queue.Count > 0)
            {
                Vector2Int cur = queue.Dequeue();
                if (_cells[cur.x, cur.y] == CellType.Empty && (used == null || !used.Contains(cur)))
                    return cur;

                for (int d = 0; d < dirs.Length; d++)
                {
                    Vector2Int nxt = cur + dirs[d];
                    if (nxt.x < 1 || nxt.x > width - 2 || nxt.y < 1 || nxt.y > height - 2) continue;
                    if (visited.Add(nxt))
                        queue.Enqueue(nxt);
                }
            }
            return clampedStart;
        }

        private static CellType MapJsonTypeToCellType(int jsonType)
        {
            switch (jsonType)
            {
                case 0: return CellType.Empty;
                case 4: return CellType.SoftObstacle;
                case 5: return CellType.HardWall;
                case 7: return CellType.Water;
                case 8: return CellType.Grass;
                case 9: return CellType.Caltrops;
                case 15: return CellType.Pits;
                case 16: return CellType.ConveyorLeft;
                case 17: return CellType.ConveyorRight;
                case 18: return CellType.ConveyorUp;
                case 19: return CellType.ConveyorDown;
                default: return CellType.Empty;
            }
        }

        private static bool IsConveyor(CellType ct)
        {
            return ct == CellType.ConveyorLeft || ct == CellType.ConveyorRight ||
                   ct == CellType.ConveyorUp || ct == CellType.ConveyorDown;
        }

        private static float GetConveyorAngle(CellType ct)
        {
            switch (ct)
            {
                case CellType.ConveyorRight: return 0f;
                case CellType.ConveyorUp: return 90f;
                case CellType.ConveyorLeft: return 180f;
                case CellType.ConveyorDown: return 270f;
                default: return 0f;
            }
        }

        private void ApplyCameraColor(string bgName)
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.backgroundColor = MapThemeCatalog.GetCameraColor(bgName);
            }
        }

        private void SpawnThemeBackdrop(MapThemeCatalog.ThemeEntry theme)
        {
            Sprite bgr = theme != null && theme.bgrSprite != null ? theme.bgrSprite : mapFrameSprite;
            Sprite left = theme != null && theme.bgrLeftSprite != null ? theme.bgrLeftSprite : sideDecorLeftSprite;
            Sprite right = theme != null && theme.bgrRightSprite != null ? theme.bgrRightSprite : sideDecorRightSprite;

            if (bgr != null)
            {
                var frameGo = new GameObject("MapFrame_BGR");
                frameGo.transform.SetParent(_groundContainer, false);
                frameGo.transform.position = Vector3.zero;
                var sr = frameGo.AddComponent<SpriteRenderer>();
                sr.sprite = bgr;
                sr.sortingLayerName = "Ground";
                sr.sortingOrder = -10;
            }

            float halfBoardW = width * 0.5f * cellSize;
            float boardH = height * cellSize;
            if (left != null)
            {
                var leftGo = new GameObject("MapSideLeft");
                leftGo.transform.SetParent(_groundContainer, false);
                float scale = Mathf.Max(1f, boardH / Mathf.Max(0.01f, left.bounds.size.y));
                leftGo.transform.localScale = new Vector3(scale, scale, 1f);
                float leftHalfW = left.bounds.extents.x * scale;
                leftGo.transform.position = new Vector3(-(halfBoardW + leftHalfW - 0.05f), 0f, 0f);
                var sr = leftGo.AddComponent<SpriteRenderer>();
                sr.sprite = left;
                sr.sortingLayerName = "Ground";
                sr.sortingOrder = -20;
            }

            if (right != null)
            {
                var rightGo = new GameObject("MapSideRight");
                rightGo.transform.SetParent(_groundContainer, false);
                float scale = Mathf.Max(1f, boardH / Mathf.Max(0.01f, right.bounds.size.y));
                rightGo.transform.localScale = new Vector3(scale, scale, 1f);
                float rightHalfW = right.bounds.extents.x * scale;
                rightGo.transform.position = new Vector3(halfBoardW + rightHalfW - 0.05f, 0f, 0f);
                var sr = rightGo.AddComponent<SpriteRenderer>();
                sr.sprite = right;
                sr.sortingLayerName = "Ground";
                sr.sortingOrder = -20;
            }
        }

        public void GenerateProceduralBoard()
        {
            CurrentMapTime = 0;
            CurrentMatchTime = 180f;
            _originOffset = new Vector2(-(width - 1) * 0.5f * cellSize, -(height - 1) * 0.5f * cellSize);
            ClearExistingBoard();

            _cells = new CellType[width, height];
            _obstacleObjects = new GameObject[width, height];
            _spawnCells.Clear();
            _spawnCells.Add(new Vector2Int(1, 1));
            _spawnCells.Add(new Vector2Int(width - 2, height - 2));

            _groundContainer = new GameObject("GroundTiles").transform;
            _groundContainer.SetParent(transform, false);

            _obstacleContainer = new GameObject("Obstacles").transform;
            _obstacleContainer.SetParent(transform, false);

            SpawnThemeBackdrop(null);

            var rng = randomSeed != 0 ? new System.Random(randomSeed) : new System.Random();

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    var cell = new Vector2Int(x, y);
                    Vector3 worldPos = GridToWorld(cell);

                    Sprite groundSprite = ((x + y) % 2 == 0) ? grassLightSprite : grassDarkSprite;
                    CreateTileObject($"Ground_{x}_{y}", groundSprite, worldPos, "Ground", 0, _groundContainer, addCollider: false, addYSort: false);

                    bool isBorder = (x == 0 || x == width - 1 || y == 0 || y == height - 1);
                    bool isPillar = (!isBorder && x % 2 == 0 && y % 2 == 0);

                    if (isBorder || isPillar)
                    {
                        _cells[x, y] = CellType.HardWall;
                        Sprite wallSprite = isBorder ? hardWallSprite : (hardPillarSprite != null ? hardPillarSprite : hardWallSprite);
                        _obstacleObjects[x, y] = CreateTileObject(
                            isBorder ? $"Wall_{x}_{y}" : $"Pillar_{x}_{y}",
                            wallSprite, worldPos, "Obstacles", 0, _obstacleContainer,
                            addCollider: true, addYSort: true);
                    }
                    else if (!IsSpawnSafeZone(x, y) && rng.NextDouble() < softObstacleDensity)
                    {
                        _cells[x, y] = CellType.SoftObstacle;
                        Sprite bushSprite = (rng.Next(2) == 0 || softBushSprite2 == null) ? softBushSprite1 : softBushSprite2;
                        _obstacleObjects[x, y] = CreateTileObject(
                            $"Bush_{x}_{y}", bushSprite, worldPos, "Obstacles", 0, _obstacleContainer,
                            addCollider: true, addYSort: true);
                    }
                    else
                    {
                        _cells[x, y] = CellType.Empty;
                    }
                }
            }
        }

        public Vector2Int GetSpawnCell(int slotIndex)
        {
            if (_spawnCells.Count > 0)
            {
                int idx = Mathf.Clamp(slotIndex, 0, _spawnCells.Count - 1);
                return _spawnCells[idx];
            }
            return slotIndex == 0 ? new Vector2Int(1, 1) : new Vector2Int(width - 2, height - 2);
        }

        public IReadOnlyList<Vector2Int> GetSpawnCells() => _spawnCells;

        public Vector2 GetConveyorDirection(Vector2Int cell)
        {
            if (!IsInBounds(cell)) return Vector2.zero;
            switch (_cells[cell.x, cell.y])
            {
                case CellType.ConveyorLeft: return Vector2.left;
                case CellType.ConveyorRight: return Vector2.right;
                case CellType.ConveyorUp: return Vector2.up;
                case CellType.ConveyorDown: return Vector2.down;
                default: return Vector2.zero;
            }
        }

        private void ClearExistingBoard()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                if (Application.isPlaying)
                    Destroy(transform.GetChild(i).gameObject);
                else
                    DestroyImmediate(transform.GetChild(i).gameObject);
            }
            _activeBombs.Clear();
            _bombLandingReservations.Clear();
            _dangerCounts.Clear();
            _activePickups.Clear();
            TopologyVersion++;
        }

        private GameObject CreateColliderOnly(string objName, Vector3 worldPos, Transform parent)
        {
            var go = new GameObject(objName);
            go.transform.SetParent(parent, false);
            go.transform.position = worldPos;
            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(cellSize * 0.90f, cellSize * 0.90f);
            return go;
        }

        private GameObject CreateTileObject(
            string objName,
            Sprite sprite,
            Vector3 worldPos,
            string sortingLayer,
            int sortingOrder,
            Transform parent,
            bool addCollider,
            bool addYSort)
        {
            var go = new GameObject(objName);
            go.transform.SetParent(parent, false);
            go.transform.position = worldPos;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingLayerName = sortingLayer;
            sr.sortingOrder = sortingOrder;

            if (addCollider)
            {
                var box = go.AddComponent<BoxCollider2D>();
                box.size = new Vector2(cellSize * 0.90f, cellSize * 0.90f);
            }

            if (addYSort)
            {
                var ySort = go.AddComponent<YSortRenderer>();
                ySort.targetRenderer = sr;
                ySort.referenceTransform = go.transform;
            }

            return go;
        }

        public bool IsSpawnSafeZone(int x, int y)
        {
            if ((x == 1 && y == 1) || (x == 2 && y == 1) || (x == 1 && y == 2)) return true;
            if ((x == width - 2 && y == 1) || (x == width - 3 && y == 1) || (x == width - 2 && y == 2)) return true;
            if ((x == 1 && y == height - 2) || (x == 2 && y == height - 2) || (x == 1 && y == height - 3)) return true;
            if ((x == width - 2 && y == height - 2) || (x == width - 3 && y == height - 2) || (x == width - 2 && y == height - 3)) return true;
            return false;
        }

        public Vector3 GridToWorld(Vector2Int cell)
        {
            return new Vector3(_originOffset.x + cell.x * cellSize, _originOffset.y + cell.y * cellSize, 0f);
        }

        public Vector2Int WorldToGrid(Vector3 worldPos)
        {
            int x = Mathf.RoundToInt((worldPos.x - _originOffset.x) / cellSize);
            int y = Mathf.RoundToInt((worldPos.y - _originOffset.y) / cellSize);
            return new Vector2Int(x, y);
        }

        public bool IsInBounds(Vector2Int cell)
        {
            return cell.x >= 0 && cell.x < width && cell.y >= 0 && cell.y < height;
        }

        public CellType GetCellType(Vector2Int cell)
        {
            if (!IsInBounds(cell)) return CellType.HardWall;
            return _cells[cell.x, cell.y];
        }

        public static bool IsWalkableCellType(CellType ct)
        {
            return ct == CellType.Empty ||
                   ct == CellType.Grass ||
                   ct == CellType.Caltrops ||
                   ct == CellType.Pits ||
                   ct == CellType.ConveyorLeft ||
                   ct == CellType.ConveyorRight ||
                   ct == CellType.ConveyorUp ||
                   ct == CellType.ConveyorDown;
        }

        public static bool BlocksExplosion(CellType ct)
        {
            // PACK_19: Only HardWall blocks blast rays; Water tiles let explosions pass through!
            return ct == CellType.HardWall;
        }

        public const float FallingBlockDropDuration = 0.3f;

        public static bool ShouldEnableSuddenDeath(int selectedMode, int campStage)
        {
            // PACK_63: SuddenDeath falling blocks never activate in Zombie mode
            return !(campStage == 0 && selectedMode == 3);
        }

        public bool IsWalkable(Vector2Int cell, bool ignoreBombs = false, Vector2Int? allowedBombCell = null)
        {
            if (!IsInBounds(cell)) return false;
            if (!IsWalkableCellType(_cells[cell.x, cell.y])) return false;
            if (!ignoreBombs && HasBombAt(cell))
            {
                if (allowedBombCell.HasValue && allowedBombCell.Value == cell)
                    return true;
                return false;
            }
            return true;
        }

        public bool DestroySoftObstacle(Vector2Int cell)
        {
            if (!IsInBounds(cell)) return false;
            if (_cells[cell.x, cell.y] != CellType.SoftObstacle) return false;

            _cells[cell.x, cell.y] = CellType.Empty;
            TopologyVersion++;
            if (_obstacleObjects[cell.x, cell.y] != null)
            {
                Destroy(_obstacleObjects[cell.x, cell.y]);
                _obstacleObjects[cell.x, cell.y] = null;
            }

            TrySpawnPowerUp(cell);
            return true;
        }

        public const float ApkStandardBrickDropChance = 0.30f;
        private List<PowerUpData> _runtimePowerUpPool;

        private List<PowerUpData> GetWeightedPowerUpPool()
        {
            if (_runtimePowerUpPool != null) return _runtimePowerUpPool;
            _runtimePowerUpPool = new List<PowerUpData>();
            var existingTypes = new HashSet<PowerUpType>();
            if (powerUpTable != null)
            {
                for (int i = 0; i < powerUpTable.Length; i++)
                {
                    var p = powerUpTable[i];
                    if (p == null || PowerUpData.GetApkDropWeight(p.type) <= 0f) continue;
                    _runtimePowerUpPool.Add(p);
                    existingTypes.Add(p.type);
                }
            }

            // Ensure authentic APK Item_10, Item_11, Item_12, Item_41 exist in the brick drop pool
            AddRuntimeApkPowerUpIfMissing(existingTypes, PowerUpType.VioletMonster, "Yểm bùa (Đảo phím)", "BattleItems/Item_10");
            AddRuntimeApkPowerUpIfMissing(existingTypes, PowerUpType.BlueMonster, "Yểm bùa (Tự đặt bom)", "BattleItems/Item_11");
            AddRuntimeApkPowerUpIfMissing(existingTypes, PowerUpType.RedMonster, "Spd Max + Đá bom", "BattleItems/Item_12");
            AddRuntimeApkPowerUpIfMissing(existingTypes, PowerUpType.ResetSkill, "Hồi chiêu", "BattleItems/Item_41");
            return _runtimePowerUpPool;
        }

        private void AddRuntimeApkPowerUpIfMissing(HashSet<PowerUpType> existingTypes, PowerUpType type, string displayName, string spriteResPath)
        {
            if (existingTypes.Contains(type)) return;
            var data = ScriptableObject.CreateInstance<PowerUpData>();
            data.type = type;
            data.displayName = displayName;
            data.amount = 1f;
            data.iconSprite = Resources.Load<Sprite>(spriteResPath);
            _runtimePowerUpPool.Add(data);
            existingTypes.Add(type);
        }

        public static PowerUpData RollWeightedPowerUp(IList<PowerUpData> pool, float roll01)
        {
            if (pool == null || pool.Count == 0) return null;
            float totalWeight = 0f;
            for (int i = 0; i < pool.Count; i++)
                if (pool[i] != null) totalWeight += Mathf.Max(0f, PowerUpData.GetApkDropWeight(pool[i].type));
            if (totalWeight <= 0f) return null;

            float cursor = Mathf.Clamp01(roll01) * totalWeight;
            float acc = 0f;
            PowerUpData lastValid = null;
            for (int i = 0; i < pool.Count; i++)
            {
                if (pool[i] == null) continue;
                float w = Mathf.Max(0f, PowerUpData.GetApkDropWeight(pool[i].type));
                if (w <= 0f) continue;
                lastValid = pool[i];
                acc += w;
                if (cursor <= acc) return pool[i];
            }
            return lastValid;
        }

        private void TrySpawnPowerUp(Vector2Int cell)
        {
            if (powerUpPrefab == null) return;
            // Authentic BoomBa brick drop rate ~30% (clamps overly generous 0.42 scene default)
            float dropChance = Mathf.Min(powerUpDropChance, ApkStandardBrickDropChance);
            if (Random.value > dropChance) return;

            var pool = GetWeightedPowerUpPool();
            PowerUpData chosen = RollWeightedPowerUp(pool, Random.value);
            if (chosen == null) return;

            var pickup = Instantiate(powerUpPrefab, GridToWorld(cell), Quaternion.identity);
            pickup.Initialize(chosen, cell);
            _activePickups.Add(pickup);
        }

        public void UnregisterPickup(PowerUpPickup pickup) => _activePickups.Remove(pickup);
        public IReadOnlyList<PowerUpPickup> GetActivePickups() => _activePickups;

        public bool RegisterBomb(Vector2Int cell, Bomb.Bomb bomb)
        {
            if (bomb == null || !IsInBounds(cell)) return false;
            if (_activeBombs.TryGetValue(cell, out var existing) && existing != null && existing != bomb) return false;
            if (_bombLandingReservations.TryGetValue(cell, out var reserved) && reserved != null && reserved != bomb) return false;
            _activeBombs[cell] = bomb;
            return true;
        }

        public bool TryReserveBombLanding(Vector2Int cell, Bomb.Bomb bomb)
        {
            if (bomb == null || !IsWalkable(cell, ignoreBombs: true)) return false;
            if (_activeBombs.TryGetValue(cell, out var existing) && existing != null && existing != bomb) return false;
            if (_bombLandingReservations.TryGetValue(cell, out var reserved) && reserved != null && reserved != bomb) return false;
            _bombLandingReservations[cell] = bomb;
            return true;
        }

        public void ReleaseBombLanding(Vector2Int cell, Bomb.Bomb bomb)
        {
            if (_bombLandingReservations.TryGetValue(cell, out var reserved) && reserved == bomb)
                _bombLandingReservations.Remove(cell);
        }

        public void UnregisterBomb(Vector2Int cell, Bomb.Bomb bomb)
        {
            if (_activeBombs.TryGetValue(cell, out var existing) && existing == bomb)
                _activeBombs.Remove(cell);
        }

        public bool HasBombAt(Vector2Int cell) => _activeBombs.ContainsKey(cell) || _bombLandingReservations.ContainsKey(cell);

        public Bomb.Bomb GetBombAt(Vector2Int cell)
        {
            _activeBombs.TryGetValue(cell, out var bomb);
            return bomb;
        }

        public void AddDangerCells(IEnumerable<Vector2Int> cells)
        {
            foreach (var c in cells)
            {
                _dangerCounts.TryGetValue(c, out int count);
                _dangerCounts[c] = count + 1;
            }
        }

        public void RemoveDangerCells(IEnumerable<Vector2Int> cells)
        {
            foreach (var c in cells)
            {
                if (_dangerCounts.TryGetValue(c, out int count))
                {
                    if (count <= 1) _dangerCounts.Remove(c);
                    else _dangerCounts[c] = count - 1;
                }
            }
        }

        public bool IsCellDangerous(Vector2Int cell)
        {
            return _dangerCounts.TryGetValue(cell, out int count) && count > 0;
        }

        public List<Vector2Int> ComputeBlastCells(Vector2Int origin, int range)
        {
            var result = new List<Vector2Int> { origin };
            Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

            foreach (var dir in dirs)
            {
                for (int step = 1; step <= range; step++)
                {
                    var next = origin + dir * step;
                    if (!IsInBounds(next)) break;
                    CellType ct = _cells[next.x, next.y];
                    if (BlocksExplosion(ct)) break;
                    // PACK_19: APK PathUtil.cs skips Water cells in danger membership while letting the blast ray continue
                    if (ct == CellType.Water) continue;
                    result.Add(next);
                    if (ct == CellType.SoftObstacle) break;
                }
            }
            return result;
        }

        // ==================== BATTLE_01: SUDDEN DEATH SPIRAL ====================
        public void BuildSuddenDeathSpiral()
        {
            _suddenDeathSpiral.Clear();
            _suddenDeathIndex = 0;
            int left = 1, right = width - 2;
            int bottom = 1, top = height - 2;
            int cx = width / 2, cy = height / 2;

            while (left <= right && bottom <= top)
            {
                for (int x = left; x <= right; x++) AddSpiralCell(x, top, cx, cy);
                top--;
                for (int y = top; y >= bottom; y--) AddSpiralCell(right, y, cx, cy);
                right--;
                if (bottom <= top)
                {
                    for (int x = right; x >= left; x--) AddSpiralCell(x, bottom, cx, cy);
                    bottom++;
                }
                if (left <= right)
                {
                    for (int y = bottom; y <= top; y++) AddSpiralCell(left, y, cx, cy);
                    left++;
                }
            }
        }

        private void AddSpiralCell(int x, int y, int cx, int cy)
        {
            if (Mathf.Abs(x - cx) <= 1 && Mathf.Abs(y - cy) <= 1) return; // 3x3 center safe zone
            _suddenDeathSpiral.Add(new Vector2Int(x, y));
        }

        public bool DropNextSuddenDeathBlock()
        {
            while (_suddenDeathIndex < _suddenDeathSpiral.Count)
            {
                Vector2Int cell = _suddenDeathSpiral[_suddenDeathIndex++];
                if (GetCellType(cell) != CellType.HardWall)
                    return DropSuddenDeathBlock(cell);
            }
            return false;
        }

        public bool DropSuddenDeathBlock(Vector2Int cell)
        {
            if (!IsInBounds(cell) || _cells[cell.x, cell.y] == CellType.HardWall) return false;

            // Destroy obstacle/bomb/pickup on cell
            if (_obstacleObjects != null && _obstacleObjects[cell.x, cell.y] != null)
            {
                Destroy(_obstacleObjects[cell.x, cell.y]);
                _obstacleObjects[cell.x, cell.y] = null;
            }
            if (_activeBombs.TryGetValue(cell, out var b) && b != null)
            {
                b.DisarmWithoutExploding();
            }
            if (_bombLandingReservations.TryGetValue(cell, out var airborneBomb) && airborneBomb != null)
                airborneBomb.DisarmWithoutExploding();
            Vector3 worldPos = GridToWorld(cell);
            for (int i = _activePickups.Count - 1; i >= 0; i--)
            {
                var p = _activePickups[i];
                if (p != null && Vector2.Distance(p.transform.position, worldPos) <= 0.45f * cellSize)
                {
                    _activePickups.RemoveAt(i);
                    Destroy(p.gameObject);
                }
            }

            _cells[cell.x, cell.y] = CellType.HardWall;
            TopologyVersion++;
            LastSuddenDeathCell = cell;

            var blockGo = new GameObject($"SuddenDeathBlock_{cell.x}_{cell.y}");
            if (_obstacleContainer != null) blockGo.transform.SetParent(_obstacleContainer, false);
            blockGo.transform.position = worldPos;
            var sr = blockGo.AddComponent<SpriteRenderer>();
            sr.sprite = hardWallSprite != null ? hardWallSprite : grassDarkSprite;
            sr.color = new Color(0.353f, 0.165f, 0.165f, 1f); // #5A2A2A
            sr.sortingLayerName = "Characters";
            sr.sortingOrder = Mathf.RoundToInt(-worldPos.y * 100f) + 5;
            var box = blockGo.AddComponent<BoxCollider2D>();
            box.size = new Vector2(cellSize * 0.90f, cellSize * 0.90f);
            if (_obstacleObjects != null) _obstacleObjects[cell.x, cell.y] = blockGo;
            if (Application.isPlaying)
                StartCoroutine(TweenSuddenDeathBlockScale(blockGo.transform, FallingBlockDropDuration));

            // Crush any unit or monster standing on the cell
            float crushRadius = 0.45f * cellSize;
            for (int i = BoomBa.Player.UnitStats.AllUnits.Count - 1; i >= 0; i--)
            {
                var u = BoomBa.Player.UnitStats.AllUnits[i];
                if (u != null && u.IsAlive && Vector2.Distance(u.transform.position, worldPos) <= crushRadius)
                    u.TakeDamage(999);
            }
            for (int i = BoomBa.Monster.MonsterController.AllMonsters.Count - 1; i >= 0; i--)
            {
                var m = BoomBa.Monster.MonsterController.AllMonsters[i];
                if (m != null && m.IsAlive && Vector2.Distance(m.transform.position, worldPos) <= crushRadius)
                    m.TakeDamage(999);
            }

            CameraShake.Instance?.Shake(0.12f, 0.06f);
            return true;
        }

        private System.Collections.IEnumerator TweenSuddenDeathBlockScale(Transform target, float duration)
        {
            if (target == null) yield break;
            float dur = Mathf.Max(0.05f, duration);
            target.localScale = Vector3.zero;
            float elapsed = 0f;
            while (elapsed < dur && target != null)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / dur);
                // BackOut easing matching APK GameScene.cs:879-885
                float c1 = 1.70158f;
                float c3 = c1 + 1f;
                float s = 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
                target.localScale = Vector3.one * Mathf.Max(0f, s);
                yield return null;
            }
            if (target != null) target.localScale = Vector3.one;
        }

        private static Sprite _fallbackSquareSprite;
        private static Sprite GetOrCreateFallbackSquareSprite()
        {
            if (_fallbackSquareSprite != null) return _fallbackSquareSprite;
            var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            var cols = new Color[16 * 16];
            for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
            tex.SetPixels(cols);
            tex.Apply();
            _fallbackSquareSprite = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
            return _fallbackSquareSprite;
        }
    }
}
