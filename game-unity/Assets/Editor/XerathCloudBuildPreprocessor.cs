using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public sealed class XerathCloudBuildPreprocessor : IPreprocessBuildWithReport
{
    const string ScenePath = "Assets/Scenes/XerathCityPrototype.unity";

    public int callbackOrder => -1000;

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report == null)
            throw new BuildFailedException("XERATH build report is missing.");

        // Generate the latest playable scene on the cloud builder.
        XerathPrototypeBuilder.Build();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (!File.Exists(ScenePath))
            throw new BuildFailedException("XERATH scene generation failed: " + ScenePath);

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
            throw new BuildFailedException("XERATH scene was not enabled in Build Settings.");

        PlayerSettings.productName = "XERATH";
        PlayerSettings.SetApplicationIdentifier(
            BuildTargetGroup.Android,
            "com.fahimhowi.xerathgame");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

        Debug.Log("XERATH cloud build preflight completed. Scene: " + ScenePath);
    }
}
