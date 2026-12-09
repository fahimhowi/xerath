using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

[InitializeOnLoad]
public class XerathCloudBuildPreprocessor : IPreprocessBuildWithReport
{
    const string ScenePath = "Assets/Scenes/XerathCityPrototype.unity";

    public int callbackOrder => -1000;

    // Unity Cloud Build may not invoke a configured Pre-Export method.
    // Ensure the scene is generated as soon as the Editor loads the scripts.
    static XerathCloudBuildPreprocessor()
    {
        EditorApplication.delayCall += EnsureSceneBeforeBuild;
    }

    [InitializeOnLoadMethod]
    static void QueueSceneSetup()
    {
        EditorApplication.delayCall += EnsureSceneBeforeBuild;
    }

    static void EnsureSceneBeforeBuild()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += EnsureSceneBeforeBuild;
            return;
        }

        if (!IsSceneReady())
        {
            Debug.Log("XERATH scene missing or disabled. Generating it during Editor initialization.");
            XerathPrototypeBuilder.Build();
        }

        FinalizeBuildSetup();
    }

    // Optional Unity Build Automation Pre-Export Method.
    public static void PreExport()
    {
        // Always regenerate the full prototype scene from the committed builder.
        // The repository also contains a valid starter scene so Build Settings
        // never begins with an empty scene list.
        XerathPrototypeBuilder.Build();
        FinalizeBuildSetup();
    }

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
