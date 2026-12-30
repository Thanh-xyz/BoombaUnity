using System.IO;
using UnityEngine;

namespace BoomBa.Core
{
    public static class BoomBaAssetPaths
    {
        public static string ResolveAssetPath(params string[] relativeSegments)
        {
            string streamingPath = BuildPath(Application.streamingAssetsPath, relativeSegments);
            if (File.Exists(streamingPath))
                return streamingPath;

            string editorPath = BuildPath(Application.dataPath, relativeSegments);
            if (File.Exists(editorPath))
                return editorPath;

            return streamingPath;
        }

        public static string ResolveAssetDir(params string[] relativeSegments)
        {
            string streamingDir = BuildPath(Application.streamingAssetsPath, relativeSegments);
            if (Directory.Exists(streamingDir))
                return streamingDir;

            string editorDir = BuildPath(Application.dataPath, relativeSegments);
            if (Directory.Exists(editorDir))
                return editorDir;

            return streamingDir;
        }

        private static string BuildPath(string root, string[] relativeSegments)
        {
            string result = Path.Combine(root, "BoomBaAssets");
            if (relativeSegments != null)
            {
                for (int i = 0; i < relativeSegments.Length; i++)
                {
                    if (!string.IsNullOrEmpty(relativeSegments[i]))
                        result = Path.Combine(result, relativeSegments[i]);
                }
            }
            return result;
        }
    }
}
