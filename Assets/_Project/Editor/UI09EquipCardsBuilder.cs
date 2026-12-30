#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BoomBa.Editor
{
    public static class UI09EquipCardsBuilder
    {
        private const string LobbyScenePath = "Assets/_Project/Scenes/LobbyScene.unity";
        private const string UiRoot = "Assets/BoomBaAssets/UI_Original";

        [MenuItem("BoomBa/UI_09/Wire 6 Exact YAML Equip Card Sprites")]
        public static void WireUI09CardSprites()
        {
            // Ensure 9-slice borders & Sprite import settings on all UI_09 PNGs
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_6.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_content_6_hide.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_4.png", new Vector4(14, 14, 14, 14));
            EnsureNineSlice($"{UiRoot}/common/background/bgr_round_6.png", new Vector4(14, 14, 14, 14));
            EnsureNineSlice($"{UiRoot}/equipscene/Rounded.png", new Vector4(12, 12, 12, 12));
            EnsureNineSlice($"{UiRoot}/equipscene/Rounded_hide.png", new Vector4(12, 12, 12, 12));
            EnsureNineSlice($"{UiRoot}/equipscene/bgr_label.png", new Vector4(14, 10, 14, 10));
            EnsureNineSlice($"{UiRoot}/equipscene/lable_hide.png", new Vector4(14, 10, 14, 10));
            EnsureNineSlice($"{UiRoot}/equipscene/bgr_item_lable.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/equipscene/bgr_item_lable_hide.png", new Vector4(16, 16, 16, 16));
            EnsureNineSlice($"{UiRoot}/equipscene/label_symbol.png", new Vector4(12, 8, 12, 8));
            EnsureNineSlice($"{UiRoot}/equipscene/btn_join.png", new Vector4(14, 10, 14, 10));
            EnsureNineSlice($"{UiRoot}/common/focus/focus_item_0.png", new Vector4(18, 18, 18, 18));
            EnsureNineSlice($"{UiRoot}/common/progress/progress_bar4.png", new Vector4(6, 4, 6, 4));
            EnsureNineSlice($"{UiRoot}/common/progress/progress_bar5.png", new Vector4(6, 4, 6, 4));

            EnsureFolderSprites($"{UiRoot}/danh_hieu", "ico_danh_hieu_*.png");
            EnsureFolderSprites($"{UiRoot}/pet_skills", "skill_pet*.png");
            EnsureFolderSprites($"{UiRoot}/hero_icons", "ico_chac_*.png");
            AssetDatabase.Refresh();

            var scene = EditorSceneManager.OpenScene(LobbyScenePath, OpenSceneMode.Single);
            var lobby = Object.FindFirstObjectByType<LobbySceneController>();
            if (lobby == null || lobby.equipPanel == null)
            {
                Debug.LogError("[UI_09] Missing LobbySceneController or EquipPanelController in LobbyScene!");
                return;
            }

            var ctrl = lobby.equipPanel;
            ctrl.bgrContent6Sprite = LoadSprite($"{UiRoot}/common/background/bgr_content_6.png");
            ctrl.bgrContent6HideSprite = LoadSprite($"{UiRoot}/common/background/bgr_content_6_hide.png");
            ctrl.bgrRound4Sprite = LoadSprite($"{UiRoot}/common/background/bgr_round_4.png");
            ctrl.bgrRound6Sprite = LoadSprite($"{UiRoot}/common/background/bgr_round_6.png");
            ctrl.roundedSprite = LoadSprite($"{UiRoot}/equipscene/Rounded.png");
            ctrl.roundedHideSprite = LoadSprite($"{UiRoot}/equipscene/Rounded_hide.png");
            ctrl.bgrLabelSprite = LoadSprite($"{UiRoot}/equipscene/bgr_label.png");
            ctrl.labelHideSprite = LoadSprite($"{UiRoot}/equipscene/lable_hide.png");
            ctrl.bgrItemLabelHideSprite = LoadSprite($"{UiRoot}/equipscene/bgr_item_lable_hide.png");
            ctrl.labelSymbolSprite = LoadSprite($"{UiRoot}/equipscene/label_symbol.png");
            ctrl.hpIconHideSprite = LoadSprite($"{UiRoot}/common/icon/icon_hp_hide.png");
            ctrl.atkIconHideSprite = LoadSprite($"{UiRoot}/common/icon/icon_atk_hide.png");
            ctrl.starIconSprite = LoadSprite($"{UiRoot}/common/icon/icon_star.png");
            ctrl.gemIconSprite = LoadSprite($"{UiRoot}/common/icon/gem.png");
            ctrl.bgrLvl2Sprite = LoadSprite($"{UiRoot}/common/other/bgr_lvl_2.png");
            ctrl.shapeLineSprite = LoadSprite($"{UiRoot}/common/other/Shape.png");
            ctrl.ellipseSprite = LoadSprite($"{UiRoot}/common/other/Ellipse.png");
            ctrl.progressBarBgSprite = LoadSprite($"{UiRoot}/common/progress/progress_bar4.png");
            ctrl.progressBarFillSprite = LoadSprite($"{UiRoot}/common/progress/progress_bar5.png");
            ctrl.focusItem0Sprite = LoadSprite($"{UiRoot}/common/focus/focus_item_0.png");
            ctrl.focusItem2Sprite = LoadSprite($"{UiRoot}/common/focus/focus_item_2.png");
            ctrl.maskRoundSprite = LoadSprite($"{UiRoot}/effect/mask_round.png");
            ctrl.btnJoinSprite = LoadSprite($"{UiRoot}/equipscene/btn_join.png");
            ctrl.btnUpgradeSprite = LoadSprite($"{UiRoot}/equipscene/btn_upgrade.png");
            ctrl.iconInfoHideSprite = LoadSprite($"{UiRoot}/equipscene/icon_info_hide.png");
            ctrl.infoSymbolSprite = LoadSprite($"{UiRoot}/equipscene/info_symbol.png");

            ctrl.rankPetSprites = new[]
            {
                LoadSprite($"{UiRoot}/equipscene/rank_pet_1.png"),
                LoadSprite($"{UiRoot}/equipscene/rank_pet_2.png"),
                LoadSprite($"{UiRoot}/equipscene/rank_pet_3.png"),
                LoadSprite($"{UiRoot}/equipscene/rank_pet_4.png"),
                LoadSprite($"{UiRoot}/equipscene/rank_pet_5.png"),
            };
            ctrl.btnCbOffSprite = LoadSprite($"{UiRoot}/equipscene/btn_cb.png");
            ctrl.btnCbOnSprite = LoadSprite($"{UiRoot}/equipscene/btn_cb1.png");
            ctrl.btnDbOffSprite = LoadSprite($"{UiRoot}/equipscene/bnt_db.png");
            ctrl.btnDbOnSprite = LoadSprite($"{UiRoot}/equipscene/bnt_db1.png");

            // 18 Real Symbol Banners: ico_danh_hieu_1..18.png
            ctrl.symbolBannerSprites = new Sprite[18];
            for (int i = 1; i <= 18; i++)
                ctrl.symbolBannerSprites[i - 1] = LoadSprite($"{UiRoot}/danh_hieu/ico_danh_hieu_{i}.png");

            // All 33 Pet Skill Sprites: skill_pet*.png
            var skList = new List<Sprite>();
            string skDir = $"{UiRoot}/pet_skills";
            if (Directory.Exists(skDir))
            {
                var files = Directory.GetFiles(skDir, "skill_pet*.png");
                System.Array.Sort(files);
                foreach (var f in files)
                {
                    var sp = LoadSprite(f.Replace("\\", "/"));
                    if (sp != null) skList.Add(sp);
                }
            }
            ctrl.petSkillSprites = skList.ToArray();

            EditorUtility.SetDirty(ctrl);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, LobbyScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[UI_09] Wired all 6 YAML card sprites + 18 ico_danh_hieu banners + {skList.Count} pet skill icons onto PopupEquip!");
        }

        private static void EnsureFolderSprites(string folder, string pattern)
        {
            if (!Directory.Exists(folder)) return;
            foreach (var f in Directory.GetFiles(folder, pattern))
            {
                string p = f.Replace("\\", "/");
                var imp = AssetImporter.GetAtPath(p) as TextureImporter;
                if (imp == null) continue;
                bool dirty = false;
                if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; dirty = true; }
                if (imp.spriteImportMode != SpriteImportMode.Single) { imp.spriteImportMode = SpriteImportMode.Single; dirty = true; }
                if (dirty) imp.SaveAndReimport();
            }
        }

        private static void EnsureNineSlice(string path, Vector4 border)
        {
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null) return;
            bool dirty = false;
            if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; dirty = true; }
            if (imp.spriteImportMode != SpriteImportMode.Single) { imp.spriteImportMode = SpriteImportMode.Single; dirty = true; }
            if (imp.spriteBorder != border) { imp.spriteBorder = border; dirty = true; }
            if (dirty) imp.SaveAndReimport();
        }

        private static Sprite LoadSprite(string path)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sp != null) return sp;
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.SaveAndReimport();
                sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }
            return sp;
        }
    }
}
#endif
