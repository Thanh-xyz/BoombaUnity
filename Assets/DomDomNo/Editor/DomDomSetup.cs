using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DomDomNo.EditorTools
{
    public class DomDomImporter : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/DomDomNo/Resources/")) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = assetPath.EndsWith("background.png") ? 100 : 192;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            if (assetPath.EndsWith("panel.png")) importer.spriteBorder = new Vector4(56, 56, 56, 56);
        }
    }

    public static class DomDomSetup
    {
        private const string ScenePath = "Assets/DomDomNo/Scenes/DomDomNo.unity";

        [MenuItem("DomDomNo/Tạo lại scene")]
        public static void CreateScene()
        {
            if (!AssetDatabase.IsValidFolder("Assets/DomDomNo/Scenes"))
                AssetDatabase.CreateFolder("Assets/DomDomNo", "Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cam.tag = "MainCamera";
            cam.transform.position = new Vector3(0f, 0f, -10f);
            var camera = cam.GetComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.08f, 0.09f, 0.22f);

            new GameObject("Game", typeof(GameController));
            EditorSceneManager.SaveScene(scene, ScenePath);

            // Đưa lên đầu build, giữ nguyên các scene khác.
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(s => s.path == ScenePath);
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
