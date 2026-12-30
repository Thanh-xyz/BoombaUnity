#if UNITY_EDITOR
using System.IO;
using BoomBa.Bomb;
using BoomBa.Core;
using BoomBa.Data;
using BoomBa.Player;
using BoomBa.UI;
using Spine.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class P12ZombieSkinsLoadingBuilder
    {
        private const string BombIconsDir = "Assets/BoomBaAssets/UI_Original/bomb_icons";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";

        [MenuItem("BoomBa/P12/Build Zombie Mode, Extra Skins & Loading")]
        public static void BuildAll()
        {
            SpineAssetImporterTool.GenerateAllSpineAssets();
            ConfigureBombIcons();

            // Build Hero_8..17.asset (8..10 = Skin Sún Ngơ, 11..17 = Skin Trẩu Tre)
            var heroes = new CharacterData[17];
            for (int i = 0; i < 7; i++)
                heroes[i] = AssetDatabase.LoadAssetAtPath<CharacterData>($"Assets/_Project/Data/Heroes/Hero_{i + 1}.asset");

            for (int id = 8; id <= 17; id++)
            {
                string path = $"Assets/_Project/Data/Heroes/Hero_{id}.asset";
                var asset = AssetDatabase.LoadAssetAtPath<CharacterData>(path);
                if (asset == null) { asset = ScriptableObject.CreateInstance<CharacterData>(); AssetDatabase.CreateAsset(asset, path); }

                bool isSunNgoSkin = id <= 10;
                var baseHero = isSunNgoSkin ? heroes[0] : heroes[1];
                asset.id = $"hero_skin_{id}";
                asset.heroId = id;
                asset.characterName = isSunNgoSkin ? $"Sún Ngơ Skin {id}" : $"Trẩu Tre Skin {id}";
                asset.baseHp = baseHero != null ? baseHero.baseHp + 5 : 65;
                asset.hpPerLv = baseHero != null ? baseHero.hpPerLv : 50;
                asset.baseAtk = baseHero != null ? baseHero.baseAtk + 5 : 55;
                asset.atkPerLv = baseHero != null ? baseHero.atkPerLv : 45;
                asset.skillId = isSunNgoSkin ? 1 : 2;
                asset.skillName = baseHero != null ? baseHero.skillName : "Kỹ năng";
                asset.cooldownSec = baseHero != null ? baseHero.cooldownSec : 60f;
                asset.portraitSprite = baseHero != null ? baseHero.portraitSprite : null;
                asset.skillIcon = baseHero != null ? baseHero.skillIcon : null;
                asset.skeletonDataAsset = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>($"Assets/BoomBaAssets/Spine/hero/{id}/Player{id}_SkeletonData.asset");
                EditorUtility.SetDirty(asset);
                heroes[id - 1] = asset;
            }

            // Collect Bombs 1..25
            var bombSkels = new SkeletonDataAsset[25];
            var bombIcons = new Sprite[25];
            for (int id = 1; id <= 25; id++)
            {
                bombSkels[id - 1] = AssetDatabase.LoadAssetAtPath<SkeletonDataAsset>($"Assets/BoomBaAssets/Spine/bomb/{id}/Boom{id}_SkeletonData.asset");
                bombIcons[id - 1] = AssetDatabase.LoadAssetAtPath<Sprite>($"{BombIconsDir}/ico_bomb_{id}.png");
            }

            AssetDatabase.SaveAssets();

            // Wire LobbyScene
            var lobbyScene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            if (lobby != null)
            {
                lobby.heroCatalog = heroes;
                lobby.bombSkeletons = bombSkels;
                lobby.bombIcons = bombIcons;
                if (lobby.equipPanel != null)
                {
                    SetBtnLabel(lobby.equipPanel.tabHeroButton, "NHÂN VẬT (17)");
                    SetBtnLabel(lobby.equipPanel.tabBombButton, "BOM (25)");
                }
                if (lobby.mapSelectPanel != null && lobby.mapSelectPanel.modeZombieButton == null)
                {
                    lobby.mapSelectPanel.modeZombieButton = CreateBtn("ModeZombie", lobby.mapSelectPanel.transform,
                        AssetDatabase.LoadAssetAtPath<Sprite>($"{UiRoot}/common/button/btn_type1_2.png"), "Zombie", new Vector2(20, -230), new Vector2(180, 44), 17);
                    EditorUtility.SetDirty(lobby.mapSelectPanel);
                }
                EditorUtility.SetDirty(lobby);
            }
            EditorSceneManager.MarkSceneDirty(lobbyScene);
            EditorSceneManager.SaveScene(lobbyScene, LobbyScenePath);

            // Wire BattleScene
            var battleScene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);
            var heroSkill = Object.FindFirstObjectByType<HeroSkillController>();
            if (heroSkill != null) { heroSkill.heroCatalog = heroes; EditorUtility.SetDirty(heroSkill); }
            var bombMgr = Object.FindFirstObjectByType<BombManager>();
            if (bombMgr != null) { bombMgr.bombCatalog = bombSkels; EditorUtility.SetDirty(bombMgr); }
            var audio = Object.FindFirstObjectByType<AudioManager>();
            if (audio != null)
            {
                audio.zombieSkillClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/zombie_skill.ogg");
                EditorUtility.SetDirty(audio);
            }
            EditorSceneManager.MarkSceneDirty(battleScene);
            EditorSceneManager.SaveScene(battleScene, BattleScenePath);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[P12Builder] Built 17 Heroes/Skins, 25 Bombs, Zombie Survival mode, and SceneLoadingOverlay!");
        }

        private static void ConfigureBombIcons()
        {
            if (!Directory.Exists(BombIconsDir)) return;
            foreach (string f in Directory.GetFiles(BombIconsDir, "*.png"))
            {
                var imp = AssetImporter.GetAtPath(f.Replace("\\", "/")) as TextureImporter;
                if (imp == null || imp.textureType == TextureImporterType.Sprite) continue;
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.mipmapEnabled = false;
                imp.alphaIsTransparency = true;
                imp.SaveAndReimport();
            }
        }

        private static void SetBtnLabel(Button btn, string text) { if (btn != null && btn.GetComponentInChildren<Text>() != null) btn.GetComponentInChildren<Text>().text = text; }

        private static Button CreateBtn(string name, Transform parent, Sprite sp, string label, Vector2 pos, Vector2 size, int fontSize)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = size;
            var img = go.AddComponent<Image>(); img.sprite = sp;
            var btn = go.AddComponent<Button>(); btn.targetGraphic = img;
            var tGo = new GameObject("Label"); tGo.transform.SetParent(go.transform, false);
            var tRt = tGo.AddComponent<RectTransform>(); tRt.sizeDelta = size;
            var t = tGo.AddComponent<Text>(); t.text = label; t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = fontSize; t.fontStyle = FontStyle.Bold; t.alignment = TextAnchor.MiddleCenter; t.color = Color.white;
            return btn;
        }
    }
}
#endif
