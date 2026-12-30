#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using BoomBa.Core;
using BoomBa.Data;
using BoomBa.Grid;
using UnityEditor;
using UnityEngine;

namespace BoomBa.Editor
{
    public class MapJsonAuditorWindow : EditorWindow
    {
        private class AuditRow
        {
            public int mapId;
            public string theme;
            public int width;
            public int height;
            public int objItemCount;
            public int spawnCount;
            public int monsterCount;
            public int itemCount;
            public bool hasSpecialTerrain;
            public bool isPvpEligible;
            public List<string> issues = new List<string>();
            public List<string> suggestions = new List<string>();
            public bool HasIssues => issues.Count > 0;
        }

        private const string MapFolder = "BoomBaAssets/Database/map";
        private const string CatalogAssetPath = "Assets/_Project/Data/MapThemeCatalog.asset";
        private static readonly HashSet<int> ValidBoxTypes = new HashSet<int> { 0, 4, 5, 7, 8, 9, 15, 16, 17, 18, 19 };
        private static readonly HashSet<int> SpecialBoxTypes = new HashSet<int> { 8, 9, 15, 16, 17, 18, 19 };

        private List<AuditRow> _rows = new List<AuditRow>();
        private Vector2 _scroll;
        private int _filterTab; // 0=All, 1=Issues, 2=Clean PvP, 3=Special Terrain
        private int _cleanCount;
        private int _issueCount;
        private int _pvpCount;

        [MenuItem("BoomBa/Map/Audit All 267 Maps (Window)")]
        public static void OpenWindow()
        {
            var win = GetWindow<MapJsonAuditorWindow>("267-Map Auditor");
            win.minSize = new Vector2(760f, 480f);
            win.RunAudit();
            win.Show();
        }

        [MenuItem("BoomBa/Map/Export 267-Map Audit Report")]
        public static void ExportAuditReport()
        {
            var rows = ScanAllMaps(out int clean, out int issues, out int pvp);
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string outDir = Path.Combine(projectRoot, "_handoff");
            Directory.CreateDirectory(outDir);
            string outPath = Path.Combine(outDir, "MAP_AUDIT_REPORT.md");

            var sb = new StringBuilder();
            sb.AppendLine("# Báo Cáo Audit Toàn Bộ 267 Map JSON (MAP_FIX_02)");
            sb.AppendLine();
            sb.AppendLine($"- **Ngày xuất:** {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"- **Tổng số map:** **{rows.Count}**");
            sb.AppendLine($"- **Map sạch (0 cảnh báo/lỗi):** **{clean}**");
            sb.AppendLine($"- **Map có cảnh báo / lỗi:** **{issues}**");
            sb.AppendLine($"- **Map PvP hợp lệ:** **{pvp}**");
            sb.AppendLine();
            sb.AppendLine("## Tổng hợp các map có cảnh báo / lỗi / `items[]`");
            sb.AppendLine();
            sb.AppendLine("| Map ID | Theme | Size | `obj_item` | Spawns | Monsters | `items[]` | Vấn đề | Đề xuất sửa |");
            sb.AppendLine("|---:|---|---:|---:|---:|---:|---:|---|---|");

            foreach (var r in rows)
            {
                if (!r.HasIssues && r.itemCount == 0) continue;
                string issStr = r.issues.Count > 0 ? string.Join("; ", r.issues) : "—";
                string sugStr = r.suggestions.Count > 0 ? string.Join("; ", r.suggestions) : "—";
                sb.AppendLine($"| `{r.mapId}` | `{r.theme}` | {r.width}×{r.height} | {r.objItemCount} | {r.spawnCount} | {r.monsterCount} | {r.itemCount} | {issStr} | {sugStr} |");
            }

            sb.AppendLine();
            sb.AppendLine("## Danh sách đầy đủ 267 Map");
            sb.AppendLine();
            sb.AppendLine("| Map ID | Theme | `obj_item` | Spawns | Monsters | PvP | Đặc biệt | Trạng thái |");
            sb.AppendLine("|---:|---|---:|---:|---:|:---:|:---:|---|");
            foreach (var r in rows)
            {
                string st = r.HasIssues ? $"WARN ({r.issues.Count})" : "OK";
                sb.AppendLine($"| `{r.mapId}` | `{r.theme}` | {r.objItemCount} | {r.spawnCount} | {r.monsterCount} | {(r.isPvpEligible ? "✓" : "—")} | {(r.hasSpecialTerrain ? "✓" : "—")} | {st} |");
            }

            File.WriteAllText(outPath, sb.ToString(), Encoding.UTF8);
            Debug.Log($"[MapJsonAuditor] Exported {rows.Count} maps (clean={clean}, issues={issues}, pvp={pvp}) to {outPath}");
        }

        private void OnEnable()
        {
            if (_rows == null || _rows.Count == 0)
                RunAudit();
        }

        private void RunAudit()
        {
            _rows = ScanAllMaps(out _cleanCount, out _issueCount, out _pvpCount);
            Repaint();
        }

        private void OnGUI()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            if (GUILayout.Button("Quét lại 267 map", EditorStyles.toolbarButton, GUILayout.Width(120)))
                RunAudit();
            if (GUILayout.Button("Xuất báo cáo .md", EditorStyles.toolbarButton, GUILayout.Width(130)))
                ExportAuditReport();
            GUILayout.FlexibleSpace();
            GUILayout.Label($"Tổng: {_rows.Count}  |  Sạch: {_cleanCount}  |  Lỗi/Cảnh báo: {_issueCount}  |  PvP: {_pvpCount}", EditorStyles.miniLabel);
            EditorGUILayout.EndHorizontal();

            _filterTab = GUILayout.Toolbar(_filterTab, new[]
            {
                $"Tất cả ({_rows.Count})",
                $"Chỉ map lỗi / cảnh báo ({_issueCount})",
                $"PvP sạch ({_pvpCount})",
                "Địa hình đặc biệt"
            });

            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            foreach (var r in _rows)
            {
                if (_filterTab == 1 && !r.HasIssues) continue;
                if (_filterTab == 2 && (!r.isPvpEligible || r.HasIssues)) continue;
                if (_filterTab == 3 && !r.hasSpecialTerrain) continue;

                EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                EditorGUILayout.BeginHorizontal();
                GUILayout.Label($"#{r.mapId}", EditorStyles.boldLabel, GUILayout.Width(64));
                GUILayout.Label(r.theme, GUILayout.Width(76));
                GUILayout.Label($"obj:{r.objItemCount}", GUILayout.Width(64));
                GUILayout.Label($"sp:{r.spawnCount}", GUILayout.Width(46));
                GUILayout.Label($"mon:{r.monsterCount}", GUILayout.Width(56));
                GUILayout.Label($"item:{r.itemCount}", GUILayout.Width(58));
                GUILayout.Label(r.HasIssues ? string.Join(" | ", r.issues) : "OK", EditorStyles.wordWrappedMiniLabel);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Test trong BattleScene", GUILayout.Width(148)))
                {
                    GameSessionConfig.SelectedMapId = r.mapId;
                    GameSessionConfig.UserManuallyPickedMap = true;
                    if (Application.isPlaying && GridManager.Instance != null)
                        GridManager.Instance.LoadMapById(r.mapId);
                    else
                        Debug.Log($"[MapJsonAuditor] Selected map_{r.mapId} for next BattleScene run.");
                }
                EditorGUILayout.EndHorizontal();

                if (r.suggestions.Count > 0)
                    EditorGUILayout.LabelField("Đề xuất:", string.Join("; ", r.suggestions), EditorStyles.miniLabel);

                EditorGUILayout.EndVertical();
            }
            EditorGUILayout.EndScrollView();
        }

        private static List<AuditRow> ScanAllMaps(out int cleanCount, out int issueCount, out int pvpCount)
        {
            cleanCount = 0;
            issueCount = 0;
            pvpCount = 0;
            var result = new List<AuditRow>();
            var catalog = AssetDatabase.LoadAssetAtPath<MapThemeCatalog>(CatalogAssetPath);

            string dir = Path.Combine(Application.dataPath, MapFolder);
            if (!Directory.Exists(dir)) return result;

            string[] files = Directory.GetFiles(dir, "map_*.json");
            Array.Sort(files, StringComparer.Ordinal);

            foreach (string file in files)
            {
                string fname = Path.GetFileNameWithoutExtension(file);
                if (!fname.StartsWith("map_") || !int.TryParse(fname.Substring(4), out int mapId)) continue;

                var row = new AuditRow { mapId = mapId };
                MapJsonData data;
                try
                {
                    data = JsonUtility.FromJson<MapJsonData>(File.ReadAllText(file));
                }
                catch (Exception ex)
                {
                    row.theme = "error";
                    row.issues.Add($"JSON parse error: {ex.Message}");
                    row.suggestions.Add("Kiểm tra cú pháp JSON");
                    result.Add(row);
                    issueCount++;
                    continue;
                }

                if (data == null || data.row <= 0 || data.col <= 0)
                {
                    row.theme = "invalid";
                    row.issues.Add("Dữ liệu rỗng hoặc row/col <= 0");
                    result.Add(row);
                    issueCount++;
                    continue;
                }

                row.theme = string.IsNullOrEmpty(data.background) ? "grass" : data.background.Trim().ToLowerInvariant();
                row.width = data.row;
                row.height = data.col;
                row.objItemCount = data.obj_item != null ? data.obj_item.Length : 0;
                row.spawnCount = data.player_pos != null ? data.player_pos.Length : 0;
                row.monsterCount = data.monsters != null ? data.monsters.Length : 0;
                row.itemCount = data.items != null ? data.items.Length : 0;

                var themeEntry = catalog != null ? catalog.GetTheme(row.theme) : null;
                var boxTypes = new int[row.width, row.height];
                var seenCoords = new HashSet<Vector2Int>();
                int dupCoords = 0;
                var unknownTypes = new HashSet<int>();
                int missingSprites = 0;

                if (data.box != null)
                {
                    foreach (var b in data.box)
                    {
                        if (b == null) continue;
                        if (b.posX < 0 || b.posX >= row.width || b.posY < 0 || b.posY >= row.height) continue;
                        var coord = new Vector2Int(b.posX, b.posY);
                        if (!seenCoords.Add(coord)) dupCoords++;
                        boxTypes[b.posX, b.posY] = b.type;

                        if (!ValidBoxTypes.Contains(b.type)) unknownTypes.Add(b.type);
                        if (SpecialBoxTypes.Contains(b.type)) row.hasSpecialTerrain = true;

                        if (themeEntry != null)
                        {
                            if (b.type == 5 && b.imgId > 0 && themeEntry.GetTile("Stone", b.imgId) == null) missingSprites++;
                            if (b.type == 4 && themeEntry.GetTile("Wood", b.imgId) == null) missingSprites++;
                        }
                    }
                }

                // 1. Missing perimeter walls
                int missingBorder = 0;
                for (int x = 0; x < row.width; x++)
                {
                    if (boxTypes[x, 0] != 5 && boxTypes[x, 0] != 7) missingBorder++;
                    if (boxTypes[x, row.height - 1] != 5 && boxTypes[x, row.height - 1] != 7) missingBorder++;
                }
                for (int y = 1; y < row.height - 1; y++)
                {
                    if (boxTypes[0, y] != 5 && boxTypes[0, y] != 7) missingBorder++;
                    if (boxTypes[row.width - 1, y] != 5 && boxTypes[row.width - 1, y] != 7) missingBorder++;
                }
                if (missingBorder > 0)
                {
                    row.issues.Add($"Thiếu {missingBorder} ô tường viền chu vi");
                    row.suggestions.Add("Đã tự khóa bằng EnsurePerimeterWall()");
                }

                // 2. player_pos validation
                var validSpawns = new List<Vector2Int>();
                int badSpawns = 0;
                if (row.spawnCount < 2)
                {
                    row.issues.Add($"Thiếu spawn ({row.spawnCount}<2)");
                    row.suggestions.Add("Đã bù góc an toàn trong GridManager");
                }
                if (data.player_pos != null)
                {
                    foreach (var p in data.player_pos)
                    {
                        if (p == null) continue;
                        if (p.x < 0 || p.x >= row.width || p.y < 0 || p.y >= row.height || boxTypes[p.x, p.y] != 0)
                            badSpawns++;
                        else
                            validSpawns.Add(new Vector2Int(p.x, p.y));
                    }
                }
                if (badSpawns > 0)
                {
                    row.issues.Add($"{badSpawns} spawn OOB hoặc đè type!=0");
                    row.suggestions.Add("Đã dịch BFS bằng FindNearestSafeSpawnCell()");
                }

                // 3. Isolated spawn (BFS ignoring SoftObstacle)
                if (validSpawns.Count >= 2)
                {
                    var reachable = FloodFillIgnoringSoft(validSpawns[0], boxTypes, row.width, row.height);
                    int isolated = 0;
                    for (int i = 1; i < validSpawns.Count; i++)
                        if (!reachable.Contains(validSpawns[i])) isolated++;
                    if (isolated > 0)
                    {
                        row.issues.Add($"{isolated} spawn bị cô lập");
                        row.suggestions.Add("Kiểm tra tường cứng chia cắt map");
                    }
                }

                // 4. Missing floor obj_item
                if (row.objItemCount == 0)
                {
                    row.issues.Add("Thiếu lớp sàn obj_item");
                    row.suggestions.Add("Dùng nền bgr.png mặc định");
                }
                else if (themeEntry != null && data.obj_item != null)
                {
                    foreach (var o in data.obj_item)
                    {
                        if (o != null && themeEntry.GetTile("Background", o.imgId) == null)
                            missingSprites++;
                    }
                }

                // 5. Missing sprites
                if (missingSprites > 0)
                {
                    row.issues.Add($"Thiếu {missingSprites} sprite trong MapThemeCatalog");
                    row.suggestions.Add("Chạy lại Slice Map Themes & Build Catalog");
                }

                // 6. Duplicate coords / unknown box.type
                if (dupCoords > 0)
                {
                    row.issues.Add($"Trùng {dupCoords} tọa độ box");
                    row.suggestions.Add("Kiểm tra mảng box[]");
                }
                if (unknownTypes.Count > 0)
                {
                    row.issues.Add($"box.type lạ: {string.Join(",", unknownTypes)}");
                    row.suggestions.Add("Cập nhật MapJsonTypeToCellType()");
                }

                // 7. Pre-placed items[] info
                if (row.itemCount > 0)
                {
                    row.suggestions.Add($"Có {row.itemCount} item đặt sẵn (đã spawn trong GridManager)");
                }

                row.isPvpEligible = row.monsterCount == 0 && row.spawnCount >= 2 && missingBorder == 0;
                if (row.isPvpEligible) pvpCount++;
                if (row.HasIssues) issueCount++;
                else cleanCount++;

                result.Add(row);
            }

            return result;
        }

        private static HashSet<Vector2Int> FloodFillIgnoringSoft(Vector2Int start, int[,] boxTypes, int w, int h)
        {
            var visited = new HashSet<Vector2Int>();
            var q = new Queue<Vector2Int>();
            q.Enqueue(start);
            visited.Add(start);
            Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
            while (q.Count > 0)
            {
                var c = q.Dequeue();
                for (int d = 0; d < dirs.Length; d++)
                {
                    var n = c + dirs[d];
                    if (n.x < 0 || n.x >= w || n.y < 0 || n.y >= h) continue;
                    int t = boxTypes[n.x, n.y];
                    if (t == 5 || t == 7) continue; // HardWall or Water blocks
                    if (visited.Add(n)) q.Enqueue(n);
                }
            }
            return visited;
        }
    }
}
#endif
