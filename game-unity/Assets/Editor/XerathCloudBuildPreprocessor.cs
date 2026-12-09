using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class XerathCloudBuildPreprocessor : IPreprocessBuildWithReport
{
    const string ScenePath = "Assets/Scenes/XerathCityPrototype.unity";

    public int callbackOrder => -1000;

    // Configure this as the Unity Build Automation Pre-Export Method when available.
    // This method also remains callable by Unity Cloud Build's pre-export hook.
    public static void PreExport()
    {
        XerathPrototypeBuilder.Build();
        FinalizeBuildSetup();
    }

    // Fallback: create/register the scene automatically when Unity starts its player build.
    public void OnPreprocessBuild(BuildReport report)
    {
        if (!IsSceneReady())
            XerathPrototypeBuilder.Build();

        FinalizeBuildSetup();
    }

    static bool IsSceneReady()
    {
        if (!File.Exists(ScenePath))
            return false;

        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene != null && scene.enabled && scene.path == ScenePath)
                return true;
        }

        return false;
    }

    static void FinalizeBuildSetup()
    {
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (!IsSceneReady())
            throw new BuildFailedException("XERATH scene is missing or not enabled in Build Settings: " + ScenePath);

        PlayerSettings.productName = "XERATH";
        PlayerSettings.SetApplicationIdentifier(
            BuildTargetGroup.Android,
            "com.fahimhowi.xerathgame");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

        Debug.Log("XERATH cloud build setup completed. Scene: " + ScenePath);
    }
}
