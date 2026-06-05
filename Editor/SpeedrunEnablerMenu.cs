using SpeedrunEnabler.Runtime;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SpeedrunEnabler.Editor
{
    public static class SpeedrunEnablerMenu
    {
        [MenuItem("Tools/Speedrun Enabler/Create Commands Object", false, 10)]
        public static void CreateCommandsObject()
        {
            SpeedrunEnablerCommands asset = ScriptableObject.CreateInstance<SpeedrunEnablerCommands>();

            string path = "Assets";
            foreach (Object obj in Selection.GetFiltered(typeof(Object), SelectionMode.Assets))
            {
                path = AssetDatabase.GetAssetPath(obj);
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    path = Path.GetDirectoryName(path);
                    break;
                }
            }

            string assetPathAndName = AssetDatabase.GenerateUniqueAssetPath(path + "/SpeedrunEnablerCommands.asset");

            AssetDatabase.CreateAsset(asset, assetPathAndName);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.FocusProjectWindow();
            Selection.activeObject = asset;
        }

        [MenuItem("Tools/Speedrun Enabler/Create Settings Object", false, 10)]
        public static void CreateSettingsObject()
        {
            SpeedrunEnablerSettings asset = ScriptableObject.CreateInstance<SpeedrunEnablerSettings>();

            string path = "Assets";
            foreach (Object obj in Selection.GetFiltered(typeof(Object), SelectionMode.Assets))
            {
                path = AssetDatabase.GetAssetPath(obj);
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    path = Path.GetDirectoryName(path);
                    break;
                }
            }

            string assetPathAndName = AssetDatabase.GenerateUniqueAssetPath(path + "/SpeedrunEnablerSettings.asset");

            AssetDatabase.CreateAsset(asset, assetPathAndName);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.FocusProjectWindow();
            Selection.activeObject = asset;
        }

    }
}
