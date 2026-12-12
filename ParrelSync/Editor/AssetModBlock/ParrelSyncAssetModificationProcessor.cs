using UnityEditor;
using UnityEngine;
namespace ParrelSync
{
    /// <summary>
    /// For preventing assets being modified from the clone instance.
    /// </summary>
    public class ParrelSyncAssetModificationProcessor : UnityEditor.AssetModificationProcessor
    {
        public static string[] OnWillSaveAssets(string[] paths)
        {
            if (ClonesManager.IsClone() && Preferences.AssetModPref.Value)
            {
                if (paths != null && paths.Length > 0 && !EditorQuit.IsQuiting)
                {
                    if (Preferences.AssetModPopupWarningPref.Value == 0) {
                        EditorUtility.DisplayDialog(
                            ClonesManager.ProjectName + ": Asset modifications saving detected and blocked",
                            "Asset modifications saving are blocked in the clone instance. \n\n" +
                            "This is a clone of the original project. \n" +
                            "Making changes to asset files via the clone editor is not recommended. " +
                            "Please use the original editor window if you want to make changes to the project files.\n\n" +
                            "To keep asset saving blocked without showing this pop-up or to enable asset saving in clone editors (not recommended), " +
                            "go to ParrelSync > Preferences and adjust the asset saving settings. ",
                            "OK"
                        );
                    }

                    foreach (var path in paths)
                    {
                        Debug.LogWarning("The attempt to save " + path + " was blocked.");
                    }
                }
                return new string[0] { };
            }
            return paths;
        }
    }
}