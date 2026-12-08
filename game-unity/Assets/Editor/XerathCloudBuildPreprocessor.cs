using System.IO;
using UnityEditor;
using UnityEngine;

public static class XerathCloudBuildPreprocessor
{
    const string ScenePath = "Assets/Scenes/XerathCityPrototype.unity";

    // Configure this method as the Unity Build Automation Pre-Export Method.
    public static void PreExport()
    {
        // Generate the latest playable scene before Unity exports the Android player.
        XerathPrototypeBuilder.Build();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (!File.Exists(ScenePath))
            throw new System.Exception("XERATH scene generation failed: " + ScenePath);

        bool sceneEnabled = false;
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene != null && scene.path == ScenePath && scene.enabled)
            {
                sceneEnabled = true;
                break;
            }
        }

        if (!sceneEnabled)
            throw new System.Exception("XERATH scene was not enabled in Build Settings.");

        PlayerSettings.productName = "XERATH";
        PlayerSettings.SetApplicationIdentifier(
            BuildTargetGroup.Android,
            "com.fahimhowi.xerathgame");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

        Debug.Log("XERATH cloud pre-export completed. Scene: " + ScenePath);
    }
}
