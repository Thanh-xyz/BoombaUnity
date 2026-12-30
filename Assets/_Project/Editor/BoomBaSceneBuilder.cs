#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using BoomBa.AI;
using BoomBa.Bomb;
using BoomBa.Core;
using BoomBa.Data;
using BoomBa.Grid;
using BoomBa.Player;
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class BoomBaSceneBuilder
    {
        [Serializable]
        private class DbRoot
        {
            public List<CharJson> characters;
            public List<BombJson> bombs;
        }

        [Serializable]
        private class CharJson
        {
            public string id;
            public string name;
            public int base_hp;
            public int hp_per_lv;
            public int base_atk;
            public int atk_per_lv;
            public string skill_name;
            public string skill_desc;
            public float cooldown_sec;
        }

        [Serializable]
        private class BombJson
        {
            public string id;
            public string name;
            public string element;
            public int base_atk;
        }

        [MenuItem("BoomBa/2. Build Data, Prefabs & BattleScene")]
        public static void BuildAll()
        {
            BoomBaSpriteAndLayerSetup.ConfigureSortingLayers();
            BoomBaSpriteAndLayerSetup.ConfigureSprites();

            EnsureFolder("Assets/_Project/Data");
            EnsureFolder("Assets/_Project/Prefabs");
            EnsureFolder("Assets/_Project/Scenes");

            // 1. Parse JSON and create ScriptableObjects
            DbRoot db = LoadDatabase();
            CharacterData tiLunData = CreateCharacterAsset(db, "ti_lun", "TiLun_Data",
                "Assets/BoomBaAssets/Sprites_HD/core_6_heroes/ti_lun.png",
                "Assets/BoomBaAssets/Profiles/heroes_portraits/ti_lun_portrait.png",
                "Assets/BoomBaAssets/Sprites_HD/core_6_skills/ti_lun_skill.png",
                moveSpeed: 4.5f);

            CharacterData trauTreData = CreateCharacterAsset(db, "trau_tre", "TrauTre_Data",
                "Assets/BoomBaAssets/Sprites_HD/core_6_heroes/trau_tre.png",
                "Assets/BoomBaAssets/Profiles/heroes_portraits/trau_tre_portrait.png",
                "Assets/BoomBaAssets/Sprites_HD/core_6_skills/trau_tre_skill.png",
                moveSpeed: 3.9f);

            BombData bombBiNgo = CreateBombAsset(db, "bi_ngo", "Bomb_BiNgo",
                "Assets/BoomBaAssets/Sprites_HD/core_8_bombs/bomb_bi_ngo.png");

            BombData bombNguaVan = CreateBombAsset(db, "ngua_van", "Bomb_NguaVan",
                "Assets/BoomBaAssets/Sprites_HD/core_8_bombs/bomb_ngua_van.png");

            PowerUpData puBomb = CreatePowerUpAsset("PowerUp_Bomb", PowerUpType.ExtraBomb, "+1 Bom", 1f,
                "Assets/BoomBaAssets/UI_Original/common/icon/bom.png");
            PowerUpData puFire = CreatePowerUpAsset("PowerUp_Fire", PowerUpType.ExtraFire, "+1 Lửa", 1f,
                "Assets/BoomBaAssets/UI_Original/common/icon/power.png");
            PowerUpData puSpeed = CreatePowerUpAsset("PowerUp_Speed", PowerUpType.ExtraSpeed, "+1 Tốc độ", 0.6f,
                "Assets/BoomBaAssets/UI_Original/common/icon/speed.png");
            PowerUpData puHeal = CreatePowerUpAsset("PowerUp_Heal", PowerUpType.Heal, "Hồi máu", 20f,
                "Assets/BoomBaAssets/UI_Original/common/icon/icon_hp.png");

            AssetDatabase.SaveAssets();

            // 2. Create Prefabs (60 FPS Rigidbody2D + CircleCollider2D + Modular Rig for TiLun)
            Bomb.Bomb bombPrefab = CreateBombPrefab(bombBiNgo);
            BlastEffect blastPrefab = CreateBlastPrefab();
            PowerUpPickup powerUpPrefab = CreatePowerUpPrefab(puBomb);
            GameObject playerPrefab = CreateTiLunModularRigPrefab(tiLunData, bombBiNgo);
            GameObject botPrefab = CreateUnitPrefab("Bot_TrauTre", trauTreData, bombNguaVan, isPlayer: false);

            AssetDatabase.SaveAssets();

            // 3. Build BattleScene
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // GameBootstrap (60 FPS lock)
            var bootGo = new GameObject("GameBootstrap");
            bootGo.AddComponent<GameBootstrap>();

            // Main Camera + CameraShake
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6.2f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.11f, 0.21f, 0.13f, 1f);
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<CameraShake>();

            // AudioManager (100% original APK .ogg)
            var audioGo = new GameObject("AudioManager");
            var audioMgr = audioGo.AddComponent<AudioManager>();
            audioMgr.battleBgm = LoadAudio("Assets/BoomBaAssets/Sounds/Battle_Grass_0.ogg");
            audioMgr.dropBombClip = LoadAudio("Assets/BoomBaAssets/Sounds/DropBomb.ogg");
            audioMgr.throwBombClip = LoadAudio("Assets/BoomBaAssets/Sounds/ThrowBomb.ogg");
            audioMgr.explosionClip = LoadAudio("Assets/BoomBaAssets/Sounds/explosive.ogg");
            audioMgr.itemCollectClip = LoadAudio("Assets/BoomBaAssets/Sounds/ItemCollect.ogg");
            audioMgr.powerUpClip = LoadAudio("Assets/BoomBaAssets/Sounds/powerup.ogg");
            audioMgr.healClip = LoadAudio("Assets/BoomBaAssets/Sounds/cure.ogg");
            audioMgr.jumpClip = LoadAudio("Assets/BoomBaAssets/Sounds/jump.ogg");
            audioMgr.buttonClickClip = LoadAudio("Assets/BoomBaAssets/Sounds/button_click.ogg");
            audioMgr.readyGoClip = LoadAudio("Assets/BoomBaAssets/Sounds/ReadyGo.ogg");
            audioMgr.winClip = LoadAudio("Assets/BoomBaAssets/Sounds/win.ogg");
            audioMgr.loseClip = LoadAudio("Assets/BoomBaAssets/Sounds/lose.ogg");

            // GridManager (100% original APK Grass map frame + tiles)
            var gridGo = new GameObject("GridManager");
            var gridMgr = gridGo.AddComponent<GridManager>();
            gridMgr.width = 11;
            gridMgr.height = 11;
            gridMgr.cellSize = 1f;
            gridMgr.softObstacleDensity = 0.56f;
            gridMgr.powerUpDropChance = 0.42f;
            gridMgr.mapFrameSprite = LoadSprite("Assets/BoomBaAssets/UI_Original/map/grass/bgr.png");
            gridMgr.sideDecorLeftSprite = LoadSprite("Assets/BoomBaAssets/UI_Original/map/grass/bgr_1.png");
            gridMgr.sideDecorRightSprite = LoadSprite("Assets/BoomBaAssets/UI_Original/map/grass/bgr_2.png");
            gridMgr.grassLightSprite = LoadSprite("Assets/_Project/Data/Tiles/tile_grass_light.png");
            gridMgr.grassDarkSprite = LoadSprite("Assets/_Project/Data/Tiles/tile_grass_dark.png");
            gridMgr.hardWallSprite = LoadSprite("Assets/_Project/Data/Tiles/tile_wall_hard.png");
            gridMgr.hardPillarSprite = LoadSprite("Assets/_Project/Data/Tiles/tile_pillar_hard.png");
            gridMgr.softBushSprite1 = LoadSprite("Assets/_Project/Data/Tiles/tile_bush_soft_1.png");
            gridMgr.softBushSprite2 = LoadSprite("Assets/_Project/Data/Tiles/tile_bush_soft_2.png");
            gridMgr.powerUpPrefab = powerUpPrefab;
            gridMgr.powerUpTable = new[] { puBomb, puFire, puSpeed, puHeal };

            // BombManager (100% original APK flame/glow blast sprites)
            var bombMgrGo = new GameObject("BombManager");
            var bombMgr = bombMgrGo.AddComponent<BombManager>();
            bombMgr.bombPrefab = bombPrefab;
            bombMgr.blastPrefab = blastPrefab;
            bombMgr.defaultBombData = bombBiNgo;
            bombMgr.blastCenterSprite = LoadSprite("Assets/_Project/Data/Tiles/blast_center.png");
            bombMgr.blastArmSprite = LoadSprite("Assets/_Project/Data/Tiles/blast_arm.png");
            bombMgr.blastEndSprite = LoadSprite("Assets/_Project/Data/Tiles/blast_end.png");

            // Instantiate Player & Bot
            var playerInstance = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            playerInstance.name = "Player_TiLun";
            playerInstance.transform.position = new Vector3(-4f, -4f, 0f);

            var botInstance = (GameObject)PrefabUtility.InstantiatePrefab(botPrefab);
            botInstance.name = "Bot_TrauTre";
            botInstance.transform.position = new Vector3(4f, 4f, 0f);

            var playerStats = playerInstance.GetComponent<UnitStats>();
            var playerController = playerInstance.GetComponent<PlayerController>();
            var botStats = botInstance.GetComponent<UnitStats>();

            // GameManager
            var gmGo = new GameObject("GameManager");
            var gm = gmGo.AddComponent<GameManager>();
            gm.matchDurationSeconds = 180f;
            gm.playerStats = playerStats;
            gm.botStats = botStats;

            // HUD Canvas (100% original APK sprites & fonts)
            BuildHUDCanvas(playerController, playerStats, botStats, tiLunData, trauTreData);

            // Save BattleScene
            string scenePath = "Assets/_Project/Scenes/BattleScene.unity";
            EditorSceneManager.SaveScene(scene, scenePath);

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[BoomBa] Successfully rebuilt Data, 60 FPS Prefabs, and BattleScene with 100% APK assets!");
        }

        private static GameObject CreateTiLunModularRigPrefab(CharacterData data, BombData bomb)
        {
            const string partsDir = "Assets/_Project/Art/Characters/TiLun_Parts";

            var root = new GameObject("Player_TiLun");

            // Physics: Dynamic Rigidbody2D (Gravity 0, Freeze Z, Interpolate, Continuous) + small foot CircleCollider2D
            var rb = root.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.linearDamping = 0f;

            var col = root.AddComponent<CircleCollider2D>();
            col.radius = 0.34f;
            col.offset = new Vector2(0f, -0.05f);

            // SortingGroup on root so all 7 modular rig sprites sort together as ONE cohesive 2.5D unit!
            var sortingGroup = root.AddComponent<SortingGroup>();
            sortingGroup.sortingLayerName = "Characters";
            sortingGroup.sortingOrder = 0;

            var ySort = root.AddComponent<YSortRenderer>();
            ySort.targetSortingGroup = sortingGroup;
            ySort.referenceTransform = root.transform;
            ySort.orderOffset = 5;

            // Ground anchor offset so feet align cleanly with tile center
            const float groundYOffset = -0.32f;

            // Child 1: Shadow (lowest order inside SortingGroup, fixed to ground)
            var shadowGo = CreateRigPart("Shadow", root.transform,
                $"{partsDir}/shadow.png", new Vector3(0f, groundYOffset - 0.0172f, 0f), 0);

            // Child 2: RigRoot (bounces, flips left/right, lifts during Jump)
            var rigRootGo = new GameObject("RigRoot");
            rigRootGo.transform.SetParent(root.transform, false);
            rigRootGo.transform.localPosition = new Vector3(0f, groundYOffset, 0f);

            // RigRoot children (exact pixel-matched offsets at PPU = 580)
            var footLGo = CreateRigPart("Foot_L", rigRootGo.transform,
                $"{partsDir}/foot_l.png", new Vector3(-0.0733f, 0.1122f, 0f), 1);
            var footRGo = CreateRigPart("Foot_R", rigRootGo.transform,
                $"{partsDir}/foot_r.png", new Vector3(0.0733f, 0.1122f, 0f), 1);
            var bodyGo = CreateRigPart("Body", rigRootGo.transform,
                $"{partsDir}/body.png", new Vector3(0.0009f, 0.1364f, 0f), 2);

            // Body children (inherit body bob & lean)
            var handLGo = CreateRigPart("Hand_L", bodyGo.transform,
                $"{partsDir}/hand_l.png", new Vector3(-0.2138f, 0.1623f, 0f), 3);
            var handRGo = CreateRigPart("Hand_R", bodyGo.transform,
                $"{partsDir}/hand_r.png", new Vector3(0.2094f, 0.1626f, 0f), 3);
            var headGo = CreateRigPart("Head", bodyGo.transform,
                $"{partsDir}/head.png", new Vector3(0.0543f, 0.2010f, 0f), 4);

            // Child 3: FootstepDust ParticleSystem (burst-emitted on footstep contact & landing)
            var dustGo = new GameObject("FootstepDust");
            dustGo.transform.SetParent(root.transform, false);
            dustGo.transform.localPosition = new Vector3(0f, groundYOffset + 0.02f, 0f);
            var ps = dustGo.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = true;
            main.startLifetime = 0.26f;
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.35f, 0.75f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.09f, 0.18f);
            main.startColor = new Color(0.97f, 0.94f, 0.80f, 0.72f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 40;
            var emission = ps.emission;
            emission.enabled = false; // Triggered explicitly via Emit() on footsteps & landing
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.12f;
            var sizeOverLife = ps.sizeOverLifetime;
            sizeOverLife.enabled = true;
            sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f)));
            var psRenderer = dustGo.GetComponent<ParticleSystemRenderer>();
            psRenderer.sortingLayerName = "Items";
            psRenderer.sortingOrder = 5;
            psRenderer.material = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Particle.mat");

            // CharacterRigAnimator on root
            var rigAnim = root.AddComponent<CharacterRigAnimator>();
            rigAnim.shadowTransform = shadowGo.transform;
            rigAnim.rigRoot = rigRootGo.transform;
            rigAnim.footL = footLGo.transform;
            rigAnim.footR = footRGo.transform;
            rigAnim.body = bodyGo.transform;
            rigAnim.handL = handLGo.transform;
            rigAnim.handR = handRGo.transform;
            rigAnim.head = headGo.transform;
            rigAnim.footstepDust = ps;

            // UnitStats & PlayerController
            var stats = root.AddComponent<UnitStats>();
            stats.characterData = data;
            stats.equippedBomb = bomb;
            stats.isPlayer = true;
            stats.ySortRenderer = ySort;
            stats.rigRenderers = new[]
            {
                footLGo.GetComponent<SpriteRenderer>(),
                footRGo.GetComponent<SpriteRenderer>(),
                bodyGo.GetComponent<SpriteRenderer>(),
                handLGo.GetComponent<SpriteRenderer>(),
                handRGo.GetComponent<SpriteRenderer>(),
                headGo.GetComponent<SpriteRenderer>()
            };

            var pc = root.AddComponent<PlayerController>();
            pc.rigAnimator = rigAnim;

            string path = "Assets/_Project/Prefabs/Player_TiLun.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateRigPart(string partName, Transform parent, string spritePath, Vector3 localPos, int sortingOrder)
        {
            var go = new GameObject(partName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = LoadSprite(spritePath);
            sr.sortingLayerName = "Characters";
            sr.sortingOrder = sortingOrder;
            return go;
        }

        private static GameObject CreateUnitPrefab(string prefabName, CharacterData data, BombData bomb, bool isPlayer)
        {
            var root = new GameObject(prefabName);

            // Physics: Dynamic Rigidbody2D (Gravity 0, Freeze Z, Interpolate, Continuous) + small foot CircleCollider2D
            var rb = root.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.linearDamping = 0f;

            var col = root.AddComponent<CircleCollider2D>();
            col.radius = 0.34f;
            col.offset = new Vector2(0f, -0.05f);

            // Child 1: Ground Shadow (original APK Ellipse.png)
            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(root.transform, false);
            shadowGo.transform.localPosition = new Vector3(0f, -0.28f, 0f);
            shadowGo.transform.localScale = new Vector3(0.85f, 0.50f, 1f);
            var shadowSr = shadowGo.AddComponent<SpriteRenderer>();
            shadowSr.sprite = LoadSprite("Assets/BoomBaAssets/UI_Original/gamescene/Ellipse.png");
            shadowSr.color = new Color(0.05f, 0.08f, 0.05f, 0.48f);
            shadowSr.sortingLayerName = "Ground";
            shadowSr.sortingOrder = 5;

            // Child 2: Dust ParticleSystem at feet
            var dustGo = new GameObject("DustParticles");
            dustGo.transform.SetParent(root.transform, false);
            dustGo.transform.localPosition = new Vector3(0f, -0.26f, 0f);
            var ps = dustGo.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 0.28f;
            main.startSpeed = 0.45f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.10f, 0.20f);
            main.startColor = new Color(0.92f, 0.90f, 0.78f, 0.65f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 30;
            var emission = ps.emission;
            emission.rateOverTime = 14f;
            emission.enabled = false;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.14f;
            var sizeOverLife = ps.sizeOverLifetime;
            sizeOverLife.enabled = true;
            sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f)));
            var psRenderer = dustGo.GetComponent<ParticleSystemRenderer>();
            psRenderer.sortingLayerName = "Items";
            psRenderer.sortingOrder = 5;
            psRenderer.material = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Particle.mat");

            // Child 3: Visual (HD Hero Sprite + YSortRenderer + CharacterVisualAnimator)
            var visualGo = new GameObject("Visual");
            visualGo.transform.SetParent(root.transform, false);
            visualGo.transform.localPosition = new Vector3(0f, -0.22f, 0f);
            var sr = visualGo.AddComponent<SpriteRenderer>();
            sr.sprite = data != null ? data.characterSprite : null;
            sr.sortingLayerName = "Characters";

            var ySort = visualGo.AddComponent<YSortRenderer>();
            ySort.targetRenderer = sr;
            ySort.referenceTransform = root.transform;
            ySort.orderOffset = 5;

            var visualAnim = visualGo.AddComponent<CharacterVisualAnimator>();
            visualAnim.spriteRenderer = sr;
            visualAnim.shadowTransform = shadowGo.transform;
            visualAnim.dustParticles = ps;

            // Root Stats & Controller
            var stats = root.AddComponent<UnitStats>();
            stats.characterData = data;
            stats.equippedBomb = bomb;
            stats.isPlayer = isPlayer;
            stats.visualRenderer = sr;
            stats.ySortRenderer = ySort;

            if (isPlayer)
            {
                var pc = root.AddComponent<PlayerController>();
                pc.visualAnimator = visualAnim;
            }
            else
            {
                var bot = root.AddComponent<BotController>();
                bot.visualAnimator = visualAnim;
            }

            string path = $"Assets/_Project/Prefabs/{prefabName}.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static void BuildHUDCanvas(
            PlayerController playerController,
            UnitStats playerStats,
            UnitStats botStats,
            CharacterData tiLunData,
            CharacterData trauTreData)
        {
            Font uiFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/BoomBaAssets/Fonts/UTM AvoBold.ttf");
            Font timerFont = AssetDatabase.LoadAssetAtPath<Font>("Assets/BoomBaAssets/Fonts/digital-7.ttf");
            if (uiFont == null) uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (timerFont == null) timerFont = uiFont;

            // Real APK UI Sprites
            Sprite panelRound1 = LoadSprite("Assets/BoomBaAssets/UI_Original/common/background/bgr_round_1.png");
            Sprite panelRound2 = LoadSprite("Assets/BoomBaAssets/UI_Original/common/background/bgr_round_2.png");
            Sprite timerBadgeSp = LoadSprite("Assets/BoomBaAssets/UI_Original/common/background/bgr_label_1.png");
            Sprite toastSp = LoadSprite("Assets/BoomBaAssets/UI_Original/common/background/bgr_toast.png");
            Sprite popupBgSp = LoadSprite("Assets/BoomBaAssets/UI_Original/common/bgr-popup.png");
            Sprite avatarFrameSp = LoadSprite("Assets/BoomBaAssets/UI_Original/gamescene/bgr_player.png");
            Sprite skillFrameSp = LoadSprite("Assets/BoomBaAssets/UI_Original/gamescene/bgr_me.png");
            Sprite hpBarBgSp = LoadSprite("Assets/BoomBaAssets/UI_Original/gamescene/health_bar.png");
            Sprite hpFillGreenSp = LoadSprite("Assets/BoomBaAssets/UI_Original/gamescene/health1.png");
            Sprite hpFillRedSp = LoadSprite("Assets/BoomBaAssets/UI_Original/gamescene/health2.png");
            Sprite pauseBtnSp = LoadSprite("Assets/BoomBaAssets/UI_Original/sprites/gameoffline/pause_btn.png");
            Sprite chatBtnSp = LoadSprite("Assets/BoomBaAssets/UI_Original/common/icon_chat.png");
            Sprite actionBtnGreenSp = LoadSprite("Assets/BoomBaAssets/UI_Original/common/button/btn_type1_1.png");
            Sprite actionBtnBlueSp = LoadSprite("Assets/BoomBaAssets/UI_Original/common/button/btn_type1_2.png");
            Sprite ellipseSp = LoadSprite("Assets/BoomBaAssets/UI_Original/gamescene/Ellipse.png");

            // EventSystem
            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();

            // Canvas
            var canvasGo = new GameObject("HUDCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            var hud = canvasGo.AddComponent<BattleHUD>();
            hud.playerController = playerController;
            hud.playerStats = playerStats;
            hud.botStats = botStats;
            hud.winTitleSprite = LoadSprite("Assets/BoomBaAssets/UI_Original/gamescene/popupendgame/title_Win.png");
            hud.loseTitleSprite = LoadSprite("Assets/BoomBaAssets/UI_Original/gamescene/popupendgame/title_Lose.png");

            // --- TOP-LEFT: Timer + Player Panel (APK bgr_round_1) ---
            var topLeft = CreateUIObject("TopLeftPanel", canvasGo.transform,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(16f, -16f), new Vector2(335f, 162f));
            var tlBg = topLeft.AddComponent<Image>();
            tlBg.sprite = panelRound1;
            tlBg.color = new Color(1f, 1f, 1f, 0.94f);

            // Timer badge (APK bgr_label_1)
            var timerBg = CreateUIObject("TimerBadge", topLeft.transform,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(14f, -10f), new Vector2(142f, 40f));
            var timerBgImg = timerBg.AddComponent<Image>();
            timerBgImg.sprite = timerBadgeSp;

            hud.timerText = CreateText("TimerText", timerBg.transform, "03:00", timerFont, 28,
                new Color(1f, 0.96f, 0.80f, 1f), TextAnchor.MiddleCenter);
            StretchFill(hud.timerText.rectTransform);
            AddOutline(hud.timerText.gameObject);

            // Player Portrait Frame (APK bgr_player) + Portrait
            var pFrameGo = CreateUIObject("PlayerAvatarFrame", topLeft.transform,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(14f, -56f), new Vector2(70f, 70f));
            var pFrameImg = pFrameGo.AddComponent<Image>();
            pFrameImg.sprite = avatarFrameSp;
            pFrameImg.preserveAspect = true;

            var pPortGo = CreateUIObject("PlayerPortrait", pFrameGo.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(54f, 54f));
            var pPortImg = pPortGo.AddComponent<Image>();
            pPortImg.sprite = tiLunData != null ? tiLunData.portraitSprite : null;
            pPortImg.preserveAspect = true;

            // Player Name
            var pNameText = CreateText("PlayerName", topLeft.transform, "Tí Lùn", uiFont, 20,
                new Color(1f, 0.95f, 0.78f, 1f), TextAnchor.MiddleLeft);
            SetRect(pNameText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(92f, -56f), new Vector2(220f, 26f));
            AddOutline(pNameText.gameObject);

            // Player HP Bar (APK health_bar + health1)
            var pHpBg = CreateUIObject("PlayerHpBg", topLeft.transform,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(92f, -88f), new Vector2(222f, 26f));
            var pHpBgImg = pHpBg.AddComponent<Image>();
            pHpBgImg.sprite = hpBarBgSp;

            var pHpFillGo = CreateUIObject("PlayerHpFill", pHpBg.transform,
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0f, 0.5f),
                Vector2.zero, Vector2.zero);
            hud.playerHpFill = pHpFillGo.AddComponent<Image>();
            hud.playerHpFill.sprite = hpFillGreenSp;
            hud.playerHpFill.type = Image.Type.Filled;
            hud.playerHpFill.fillMethod = Image.FillMethod.Horizontal;
            hud.playerHpFill.fillAmount = 1f;

            hud.playerHpText = CreateText("PlayerHpText", pHpBg.transform, "HP: 55/55", uiFont, 14,
                Color.white, TextAnchor.MiddleCenter);
            StretchFill(hud.playerHpText.rectTransform);
            AddOutline(hud.playerHpText.gameObject);

            // Player Stats summary
            hud.playerStatsSummaryText = CreateText("PlayerStats", topLeft.transform, "Bom: 1  |  Lửa: 2  |  Tốc: 4.5",
                uiFont, 14, new Color(1f, 0.92f, 0.68f, 1f), TextAnchor.MiddleLeft);
            SetRect(hud.playerStatsSummaryText.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(16f, -132f), new Vector2(305f, 22f));
            AddOutline(hud.playerStatsSummaryText.gameObject);

            // --- TOP-RIGHT: Bot Info Panel (APK bgr_round_2) + Pause & Chat Buttons ---
            var topRight = CreateUIObject("TopRightPanel", canvasGo.transform,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-16f, -16f), new Vector2(300f, 96f));
            var trBg = topRight.AddComponent<Image>();
            trBg.sprite = panelRound2;
            trBg.color = new Color(1f, 1f, 1f, 0.94f);

            var bFrameGo = CreateUIObject("BotAvatarFrame", topRight.transform,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-12f, -13f), new Vector2(70f, 70f));
            var bFrameImg = bFrameGo.AddComponent<Image>();
            bFrameImg.sprite = avatarFrameSp;
            bFrameImg.preserveAspect = true;

            var bPortGo = CreateUIObject("BotPortrait", bFrameGo.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(54f, 54f));
            var bPortImg = bPortGo.AddComponent<Image>();
            bPortImg.sprite = trauTreData != null ? trauTreData.portraitSprite : null;
            bPortImg.preserveAspect = true;

            var bNameText = CreateText("BotName", topRight.transform, "Trẩu Tre (Bot)", uiFont, 18,
                new Color(1f, 0.88f, 0.85f, 1f), TextAnchor.MiddleRight);
            SetRect(bNameText.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-90f, -14f), new Vector2(195f, 26f));
            AddOutline(bNameText.gameObject);

            var bHpBg = CreateUIObject("BotHpBg", topRight.transform,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-90f, -48f), new Vector2(195f, 26f));
            var bHpBgImg = bHpBg.AddComponent<Image>();
            bHpBgImg.sprite = hpBarBgSp;

            var bHpFillGo = CreateUIObject("BotHpFill", bHpBg.transform,
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0f, 0.5f),
                Vector2.zero, Vector2.zero);
            hud.botHpFill = bHpFillGo.AddComponent<Image>();
            hud.botHpFill.sprite = hpFillRedSp;
            hud.botHpFill.type = Image.Type.Filled;
            hud.botHpFill.fillMethod = Image.FillMethod.Horizontal;
            hud.botHpFill.fillAmount = 1f;

            hud.botHpText = CreateText("BotHpText", bHpBg.transform, "HP: 45/45", uiFont, 14,
                Color.white, TextAnchor.MiddleCenter);
            StretchFill(hud.botHpText.rectTransform);
            AddOutline(hud.botHpText.gameObject);

            // Pause Button (APK pause_btn.png) & Chat Button (APK icon_chat.png) under Top-Right
            var pauseBtnGo = CreateUIObject("BtnPause", canvasGo.transform,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-20f, -120f), new Vector2(54f, 54f));
            var pauseBtnImg = pauseBtnGo.AddComponent<Image>();
            pauseBtnImg.sprite = pauseBtnSp;
            pauseBtnImg.preserveAspect = true;
            hud.pauseButton = pauseBtnGo.AddComponent<Button>();

            var chatBtnGo = CreateUIObject("BtnChat", canvasGo.transform,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-84f, -120f), new Vector2(54f, 54f));
            var chatBtnImg = chatBtnGo.AddComponent<Image>();
            chatBtnImg.sprite = chatBtnSp;
            chatBtnImg.preserveAspect = true;
            hud.chatButton = chatBtnGo.AddComponent<Button>();

            // Quick Chat Toast (APK bgr_toast.png)
            var toastGo = CreateUIObject("ChatToast", canvasGo.transform,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -20f), new Vector2(360f, 48f));
            var toastImg = toastGo.AddComponent<Image>();
            toastImg.sprite = toastSp;
            hud.chatToastPanel = toastGo;
            hud.chatToastText = CreateText("ToastText", toastGo.transform, "", uiFont, 18,
                new Color(1f, 0.96f, 0.80f, 1f), TextAnchor.MiddleCenter);
            StretchFill(hud.chatToastText.rectTransform);
            AddOutline(hud.chatToastText.gameObject);
            toastGo.SetActive(false);

            // --- BOTTOM-RIGHT: Bomb & Skill Z Buttons ---
            var bombBtnGo = CreateUIObject("BtnBomb", canvasGo.transform,
                new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-26f, 30f), new Vector2(114f, 114f));
            var bombBtnImg = bombBtnGo.AddComponent<Image>();
            bombBtnImg.sprite = LoadSprite("Assets/BoomBaAssets/Sprites_HD/06_skills_hud/btn_bomb_009.png");
            bombBtnImg.preserveAspect = true;
            hud.bombButton = bombBtnGo.AddComponent<Button>();

            var bombKeyLbl = CreateText("BombKeyLabel", bombBtnGo.transform, "SPACE", uiFont, 14,
                Color.white, TextAnchor.LowerCenter);
            SetRect(bombKeyLbl.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, -20f), new Vector2(0f, 22f));
            AddOutline(bombKeyLbl.gameObject);

            // Skill Z Frame (APK bgr_me.png) + Skill Icon + Cooldown Radial
            var skillFrameGo = CreateUIObject("SkillZFrame", canvasGo.transform,
                new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-156f, 34f), new Vector2(98f, 98f));
            var skillFrameImg = skillFrameGo.AddComponent<Image>();
            skillFrameImg.sprite = skillFrameSp;
            skillFrameImg.preserveAspect = true;

            var skillBtnGo = CreateUIObject("BtnSkillZ", skillFrameGo.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(78f, 78f));
            var skillBtnImg = skillBtnGo.AddComponent<Image>();
            skillBtnImg.sprite = tiLunData != null ? tiLunData.skillIcon : null;
            skillBtnImg.preserveAspect = true;
            hud.skillButton = skillBtnGo.AddComponent<Button>();

            var cdOverlayGo = CreateUIObject("CooldownOverlay", skillBtnGo.transform,
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f),
                Vector2.zero, Vector2.zero);
            hud.skillCooldownOverlay = cdOverlayGo.AddComponent<Image>();
            hud.skillCooldownOverlay.sprite = ellipseSp;
            hud.skillCooldownOverlay.color = new Color(0f, 0f, 0f, 0.72f);
            hud.skillCooldownOverlay.type = Image.Type.Filled;
            hud.skillCooldownOverlay.fillMethod = Image.FillMethod.Radial360;
            hud.skillCooldownOverlay.fillOrigin = (int)Image.Origin360.Top;
            hud.skillCooldownOverlay.fillClockwise = false;
            hud.skillCooldownOverlay.fillAmount = 0f;
            hud.skillCooldownOverlay.raycastTarget = false;

            hud.skillCooldownText = CreateText("CooldownText", skillBtnGo.transform, "", uiFont, 26,
                Color.white, TextAnchor.MiddleCenter);
            StretchFill(hud.skillCooldownText.rectTransform);
            hud.skillCooldownText.raycastTarget = false;
            AddOutline(hud.skillCooldownText.gameObject);

            var skillKeyLbl = CreateText("SkillKeyLabel", skillFrameGo.transform, "Z - Bật nhảy", uiFont, 13,
                new Color(1f, 0.94f, 0.7f, 1f), TextAnchor.LowerCenter);
            SetRect(skillKeyLbl.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, -20f), new Vector2(40f, 22f));
            AddOutline(skillKeyLbl.gameObject);

            // --- PAUSE OVERLAY (APK bgr-popup + btn_type1_1/2) ---
            var pausePanel = CreateUIObject("PausePanel", canvasGo.transform,
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f),
                Vector2.zero, Vector2.zero);
            var pauseDim = pausePanel.AddComponent<Image>();
            pauseDim.color = new Color(0f, 0f, 0f, 0.58f);
            hud.pausePanel = pausePanel;

            var pauseBox = CreateUIObject("PauseBox", pausePanel.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(420f, 260f));
            var pauseBoxImg = pauseBox.AddComponent<Image>();
            pauseBoxImg.sprite = popupBgSp;

            var pauseTitle = CreateText("PauseTitle", pauseBox.transform, "TẠM DỪNG", uiFont, 30,
                new Color(1f, 0.94f, 0.75f, 1f), TextAnchor.MiddleCenter);
            SetRect(pauseTitle.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -26f), new Vector2(320f, 44f));
            AddOutline(pauseTitle.gameObject);

            var resumeGo = CreateUIObject("ResumeButton", pauseBox.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, 10f), new Vector2(220f, 58f));
            var resumeImg = resumeGo.AddComponent<Image>();
            resumeImg.sprite = actionBtnGreenSp;
            hud.resumeButton = resumeGo.AddComponent<Button>();
            var resumeTxt = CreateText("Text", resumeGo.transform, "TIẾP TỤC", uiFont, 22, Color.white, TextAnchor.MiddleCenter);
            StretchFill(resumeTxt.rectTransform);
            AddOutline(resumeTxt.gameObject);

            var pRestartGo = CreateUIObject("PauseRestartButton", pauseBox.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -64f), new Vector2(220f, 58f));
            var pRestartImg = pRestartGo.AddComponent<Image>();
            pRestartImg.sprite = actionBtnBlueSp;
            hud.pauseRestartButton = pRestartGo.AddComponent<Button>();
            var pRestartTxt = CreateText("Text", pRestartGo.transform, "CHƠI LẠI", uiFont, 22, Color.white, TextAnchor.MiddleCenter);
            StretchFill(pRestartTxt.rectTransform);
            AddOutline(pRestartTxt.gameObject);
            pausePanel.SetActive(false);

            // --- CENTER: End Game Overlay (APK bgr-popup + title_Win/Lose + btn_type1_1) ---
            var endPanel = CreateUIObject("EndGamePanel", canvasGo.transform,
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f),
                Vector2.zero, Vector2.zero);
            var endDim = endPanel.AddComponent<Image>();
            endDim.color = new Color(0f, 0f, 0f, 0.65f);
            hud.endGamePanel = endPanel;

            var endBox = CreateUIObject("EndPopupBox", endPanel.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(560f, 340f));
            var endBoxImg = endBox.AddComponent<Image>();
            endBoxImg.sprite = popupBgSp;

            var titleGo = CreateUIObject("TitleImage", endBox.transform,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -24f), new Vector2(460f, 120f));
            hud.endGameTitleImage = titleGo.AddComponent<Image>();
            hud.endGameTitleImage.sprite = hud.winTitleSprite;
            hud.endGameTitleImage.preserveAspect = true;

            hud.endGameSubtitleText = CreateText("Subtitle", endBox.transform, "CHÚC MỪNG!", uiFont, 24,
                new Color(1f, 0.94f, 0.78f, 1f), TextAnchor.MiddleCenter);
            SetRect(hud.endGameSubtitleText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -12f), new Vector2(500f, 44f));
            AddOutline(hud.endGameSubtitleText.gameObject);

            var restartGo = CreateUIObject("RestartButton", endBox.transform,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 32f), new Vector2(230f, 62f));
            var restartImg = restartGo.AddComponent<Image>();
            restartImg.sprite = actionBtnGreenSp;
            hud.restartButton = restartGo.AddComponent<Button>();

            var restartTxt = CreateText("Text", restartGo.transform, "CHƠI LẠI", uiFont, 24,
                Color.white, TextAnchor.MiddleCenter);
            StretchFill(restartTxt.rectTransform);
            AddOutline(restartTxt.gameObject);

            endPanel.SetActive(false);
        }

        private static void AddOutline(GameObject go)
        {
            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0.18f, 0.12f, 0.22f, 0.9f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);
        }

        private static GameObject CreateUIObject(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            SetRect(rt, anchorMin, anchorMax, pivot, pos, size);
            return go;
        }

        private static void SetRect(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        private static void StretchFill(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static Text CreateText(string name, Transform parent, string content, Font font, int fontSize, Color color, TextAnchor align)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            var t = go.AddComponent<Text>();
            t.text = content;
            t.font = font;
            t.fontSize = fontSize;
            t.color = color;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            return t;
        }

        private static DbRoot LoadDatabase()
        {
            string path = "Assets/BoomBaAssets/Profiles/characters_and_bombs_db.json";
            if (!File.Exists(path))
                return new DbRoot { characters = new List<CharJson>(), bombs = new List<BombJson>() };
            return JsonUtility.FromJson<DbRoot>(File.ReadAllText(path));
        }

        private static CharacterData CreateCharacterAsset(DbRoot db, string id, string assetName, string spritePath, string portraitPath, string skillPath, float moveSpeed)
        {
            string path = $"Assets/_Project/Data/{assetName}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<CharacterData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<CharacterData>();
                AssetDatabase.CreateAsset(asset, path);
            }

            CharJson entry = db?.characters?.Find(c => c.id == id);
            asset.id = id;
            asset.characterName = entry != null ? entry.name : assetName;
            asset.baseHp = entry != null ? entry.base_hp : 55;
            asset.hpPerLv = entry != null ? entry.hp_per_lv : 45;
            asset.baseAtk = entry != null ? entry.base_atk : 65;
            asset.atkPerLv = entry != null ? entry.atk_per_lv : 55;
            asset.skillName = entry != null ? entry.skill_name : "Bật nhảy";
            asset.skillDesc = entry != null ? entry.skill_desc : "";
            asset.cooldownSec = entry != null ? entry.cooldown_sec : 15f;
            asset.moveSpeed = moveSpeed;
            asset.startBombCount = 1;
            asset.startBombRange = 2;
            asset.characterSprite = LoadSprite(spritePath);
            asset.portraitSprite = LoadSprite(portraitPath);
            asset.skillIcon = LoadSprite(skillPath);

            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static BombData CreateBombAsset(DbRoot db, string id, string assetName, string spritePath)
        {
            string path = $"Assets/_Project/Data/{assetName}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<BombData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<BombData>();
                AssetDatabase.CreateAsset(asset, path);
            }

            BombJson entry = db?.bombs?.Find(b => b.id == id);
            asset.id = id;
            asset.bombName = entry != null ? entry.name : assetName;
            asset.element = entry != null ? entry.element : "Lửa";
            asset.baseAtk = entry != null ? entry.base_atk : 100;
            asset.fuseTime = 3.0f;
            asset.bombSprite = LoadSprite(spritePath);

            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static PowerUpData CreatePowerUpAsset(string assetName, PowerUpType type, string displayName, float amount, string iconPath)
        {
            string path = $"Assets/_Project/Data/{assetName}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<PowerUpData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<PowerUpData>();
                AssetDatabase.CreateAsset(asset, path);
            }

            asset.type = type;
            asset.displayName = displayName;
            asset.amount = amount;
            asset.iconSprite = LoadSprite(iconPath);

            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static Bomb.Bomb CreateBombPrefab(BombData defaultBomb)
        {
            var go = new GameObject("Bomb");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = defaultBomb != null ? defaultBomb.bombSprite : null;
            sr.sortingLayerName = "Bombs";
            var col = go.AddComponent<CircleCollider2D>();
            col.radius = 0.40f;
            col.isTrigger = true;
            var ySort = go.AddComponent<YSortRenderer>();
            ySort.targetRenderer = sr;
            ySort.referenceTransform = go.transform;
            go.AddComponent<Bomb.Bomb>();

            string path = "Assets/_Project/Prefabs/Bomb.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            UnityEngine.Object.DestroyImmediate(go);
            return prefab.GetComponent<Bomb.Bomb>();
        }

        private static BlastEffect CreateBlastPrefab()
        {
            var go = new GameObject("BlastEffect");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = LoadSprite("Assets/_Project/Data/Tiles/blast_center.png");
            sr.sortingLayerName = "VFX";
            go.AddComponent<BlastEffect>();

            string path = "Assets/_Project/Prefabs/BlastEffect.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            UnityEngine.Object.DestroyImmediate(go);
            return prefab.GetComponent<BlastEffect>();
        }

        private static PowerUpPickup CreatePowerUpPrefab(PowerUpData defaultPu)
        {
            var go = new GameObject("PowerUpPickup");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = defaultPu != null ? defaultPu.iconSprite : null;
            sr.sortingLayerName = "Items";
            go.AddComponent<PowerUpPickup>();

            string path = "Assets/_Project/Prefabs/PowerUpPickup.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            UnityEngine.Object.DestroyImmediate(go);
            return prefab.GetComponent<PowerUpPickup>();
        }

        private static Sprite LoadSprite(string path)
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (s == null) Debug.LogWarning($"[BoomBa] Missing Sprite at {path}");
            return s;
        }

        private static AudioClip LoadAudio(string path)
        {
            var c = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (c == null) Debug.LogWarning($"[BoomBa] Missing AudioClip at {path}");
            return c;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
            string leaf = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
                EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }
}
#endif
