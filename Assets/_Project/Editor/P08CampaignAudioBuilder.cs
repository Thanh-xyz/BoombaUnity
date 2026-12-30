#if UNITY_EDITOR
using BoomBa.Core;
using BoomBa.Monster;
using BoomBa.UI;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class P08CampaignAudioBuilder
    {
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";

        [MenuItem("BoomBa/P08/Build Campaign UI & Audio Controls")]
        public static void BuildAll()
        {
            WireLobbyScene();
            WireBattleScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[P08Builder] Built CampaignPanel (15 stages + 5 Bosses), Music/SFX toggles, Boss HP Bar, and Theme BGM!");
        }

        private static void WireLobbyScene()
        {
            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (lobby == null || canvas == null) return;

            lobby.bgmClipAlt = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/background_1.ogg");

            if (lobby.campaignButton == null)
                lobby.campaignButton = CreateBtn("CampaignButton", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_1.png"), "CHIẾN DỊCH PvE\n(15 Ải + 5 Boss)", new Vector2(-430, 145), new Vector2(200, 62), 18);

            if (lobby.musicToggleButton == null)
                lobby.musicToggleButton = CreateBtn("MusicToggleBtn", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "Nhạc: BẬT", new Vector2(-530, -315), new Vector2(125, 42), 16);
            if (lobby.sfxToggleButton == null)
                lobby.sfxToggleButton = CreateBtn("SfxToggleBtn", canvas.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "SFX: BẬT", new Vector2(-395, -315), new Vector2(125, 42), 16);

            if (lobby.campaignPanel == null)
            {
                var panel = CreatePanel("CampaignPanel", canvas.transform, LoadSprite($"{UiRoot}/equipscene/bgr_char.png"), new Vector2(140, -25), new Vector2(820, 520));
                var cp = panel.AddComponent<CampaignPanelController>();
                cp.headerStarsText = CreateTxt("HeaderStars", panel.transform, "CHIẾN DỊCH PvE (0/30 ★)", new Vector2(-20, 215), new Vector2(640, 42), 24, Color.yellow);
                cp.closeButton = CreateBtn("CloseCampaign", panel.transform, LoadSprite($"{UiRoot}/common/button/btn_close_1.png"), "", new Vector2(375, 225), new Vector2(52, 52), 18);

                cp.stageButtons = new Button[15];
                cp.stageLabels = new Text[15];
                for (int i = 0; i < 15; i++)
                {
                    int col = i % 5;
                    int row = i / 5;
                    Vector2 pos = new Vector2(-290 + col * 145, 130 - row * 85);
                    var b = CreateBtn($"Stage_{i + 1}", panel.transform, LoadSprite($"{UiRoot}/roomscene/complete_map.png"), $"Ải {i + 1}", pos, new Vector2(132, 72), 16);
                    cp.stageButtons[i] = b;
                    cp.stageLabels[i] = b.GetComponentInChildren<Text>();
                }

                CreateTxt("BossRowTitle", panel.transform, "THỬ THÁCH 5 BOSS (SPINE 3.4.02):", new Vector2(0, -115), new Vector2(520, 32), 19, new Color(1f, 0.7f, 0.3f, 1f));
                cp.bossButtons = new Button[5];
                for (int bIdx = 0; bIdx < 5; bIdx++)
                {
                    Vector2 pos = new Vector2(-300 + bIdx * 150, -175);
                    cp.bossButtons[bIdx] = CreateBtn($"BossBtn_{bIdx}", panel.transform, LoadSprite($"{UiRoot}/roomscene/map_boss.png"), CampaignPanelController.FiveBossChallenges[bIdx].label, pos, new Vector2(140, 62), 14);
                }

                lobby.campaignPanel = cp;
            }

            EditorUtility.SetDirty(lobby);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
        }

        private static void WireBattleScene()
        {
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);

            // Wire Theme BGM on AudioManager
            var audio = Object.FindFirstObjectByType<AudioManager>();
            if (audio != null)
            {
                audio.grassBattleBgms = new[]
                {
                    AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/Battle_Grass_0.ogg"),
                    AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/Battle_Grass_1.ogg"),
                    AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/Battle_Grass_2.ogg"),
                    AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/Battle_Grass_3.ogg"),
                };
                audio.iceBattleBgm = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/Battle_Ice.ogg");
                EditorUtility.SetDirty(audio);
            }

            // Wire Shield VFX on MonsterSpawner
            var spawner = Object.FindFirstObjectByType<MonsterSpawner>();
            if (spawner != null)
            {
                spawner.shieldVfxAsset = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/game/shield/Shield_SkeletonData.asset");
                EditorUtility.SetDirty(spawner);
            }

            // Wire Boss HP Bar, StageClear VFX, and Pause Music/SFX toggles on BattleHUD
            var hud = Object.FindFirstObjectByType<BattleHUD>();
            var canvas = Object.FindFirstObjectByType<Canvas>();
            if (hud != null && canvas != null)
            {
                hud.stageClearVfx = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>("Assets/BoomBaAssets/Spine/effect/stageclear/skeleton_SkeletonData.asset");

                if (hud.bossHpPanel == null)
                {
                    var barPanel = CreatePanel("BossHpPanel", canvas.transform, null, new Vector2(0, 315), new Vector2(460, 44));
                    barPanel.GetComponent<Image>().color = new Color(0.15f, 0.05f, 0.05f, 0.85f);

                    var fillGo = new GameObject("BossHpFill");
                    fillGo.transform.SetParent(barPanel.transform, false);
                    var fRt = fillGo.AddComponent<RectTransform>();
                    fRt.anchorMin = Vector2.zero; fRt.anchorMax = Vector2.one;
                    fRt.offsetMin = new Vector2(4, 4); fRt.offsetMax = new Vector2(-4, -4);
                    var fImg = fillGo.AddComponent<Image>();
                    fImg.color = new Color(0.88f, 0.16f, 0.16f, 1f);
                    fImg.type = Image.Type.Filled;
                    fImg.fillMethod = Image.FillMethod.Horizontal;

                    var txt = CreateTxt("BossHpText", barPanel.transform, "BOSS — HP: 200/200", Vector2.zero, new Vector2(440, 36), 18, Color.white);
                    hud.bossHpPanel = barPanel;
                    hud.bossHpFill = fImg;
                    hud.bossHpText = txt;
                }

                if (hud.pausePanel != null)
                {
                    if (hud.pauseMusicButton == null)
                        hud.pauseMusicButton = CreateBtn("PauseMusicBtn", hud.pausePanel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "Nhạc: BẬT", new Vector2(-95, -195), new Vector2(165, 46), 17);
                    if (hud.pauseSfxButton == null)
                        hud.pauseSfxButton = CreateBtn("PauseSfxBtn", hud.pausePanel.transform, LoadSprite($"{UiRoot}/common/button/btn_type1_2.png"), "SFX: BẬT", new Vector2(95, -195), new Vector2(165, 46), 17);
                }

                EditorUtility.SetDirty(hud);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
        }

        private static GameObject CreatePanel(string name, Transform parent, Sprite sp, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.AddComponent<Image>();
            img.sprite = sp;
            if (sp == null) img.color = new Color(0.1f, 0.14f, 0.22f, 0.94f);
            return go;
        }

        private static Text CreateTxt(string name, Transform parent, string text, Vector2 pos, Vector2 size, int fontSize, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var t = go.AddComponent<Text>();
            t.text = text;
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = fontSize;
            t.fontStyle = FontStyle.Bold;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            var o = go.AddComponent<Outline>();
            o.effectColor = new Color(0f, 0f, 0f, 0.7f);
            return t;
        }

        private static Button CreateBtn(string name, Transform parent, Sprite sp, string label, Vector2 pos, Vector2 size, int fontSize)
        {
            var go = CreatePanel(name, parent, sp, pos, size);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = go.GetComponent<Image>();
            if (!string.IsNullOrEmpty(label))
                CreateTxt("Label", go.transform, label, Vector2.zero, size - new Vector2(8, 4), fontSize, Color.white);
            return btn;
        }

        private static Sprite LoadSprite(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
#endif
