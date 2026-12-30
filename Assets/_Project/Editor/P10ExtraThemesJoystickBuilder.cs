#if UNITY_EDITOR
using BoomBa.Core;
using BoomBa.Player;
using BoomBa.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace BoomBa.Editor
{
    public static class P10ExtraThemesJoystickBuilder
    {
        private const string BattleScenePath = "Assets/_Project/Scenes/BattleScene.unity";
        private const string CirclePath = "Assets/BoomBaAssets/UI_Original/homescene/circle.png";

        [MenuItem("BoomBa/P10/Build 10 Themes, Mechanics & Joystick")]
        public static void BuildAll()
        {
            // 1. Slice all 10 map themes (including Sea, Angcovat, Gold1, Gold)
            MapThemeAtlasSlicer.SliceAllAndBuildCatalog();

            // 2. Wire BattleScene: VirtualJoystick + P10 AudioClips
            var scene = EditorSceneManager.OpenScene(BattleScenePath, OpenSceneMode.Single);

            var audio = Object.FindFirstObjectByType<AudioManager>();
            if (audio != null)
            {
                audio.caltropsClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/caltrops.ogg");
                audio.jumpBombClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/jumpBomb.ogg");
                audio.dustClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/BoomBaAssets/Sounds/dust.ogg");
                EditorUtility.SetDirty(audio);
            }

            var canvas = Object.FindFirstObjectByType<Canvas>();
            var player = Object.FindFirstObjectByType<PlayerController>();
            if (canvas != null && Object.FindFirstObjectByType<VirtualJoystick>() == null)
            {
                Sprite circleSp = AssetDatabase.LoadAssetAtPath<Sprite>(CirclePath);
                var bgGo = new GameObject("VirtualJoystick");
                bgGo.transform.SetParent(canvas.transform, false);
                var bgRt = bgGo.AddComponent<RectTransform>();
                bgRt.anchorMin = new Vector2(0f, 0f);
                bgRt.anchorMax = new Vector2(0f, 0f);
                bgRt.pivot = new Vector2(0.5f, 0.5f);
                bgRt.anchoredPosition = new Vector2(115f, 115f);
                bgRt.sizeDelta = new Vector2(140f, 140f);
                var bgImg = bgGo.AddComponent<Image>();
                bgImg.sprite = circleSp;
                bgImg.color = new Color(1f, 1f, 1f, 0.28f);

                var handleGo = new GameObject("Handle");
                handleGo.transform.SetParent(bgGo.transform, false);
                var hRt = handleGo.AddComponent<RectTransform>();
                hRt.anchoredPosition = Vector2.zero;
                hRt.sizeDelta = new Vector2(58f, 58f);
                var hImg = handleGo.AddComponent<Image>();
                hImg.sprite = circleSp;
                hImg.color = new Color(0.95f, 0.95f, 1f, 0.72f);

                var vj = bgGo.AddComponent<VirtualJoystick>();
                vj.background = bgRt;
                vj.handle = hRt;
                vj.targetPlayer = player;
                EditorUtility.SetDirty(vj);
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BattleScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[P10Builder] Built 10/10 Map Themes, P10 SFX, and VirtualJoystick in BattleScene!");
        }
    }
}
#endif
