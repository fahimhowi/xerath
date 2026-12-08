using UnityEngine;

public class GraphicsSettingsManager : MonoBehaviour
{
    void Awake()
    {
        QualitySettings.vSyncCount = 0;
        SetFPS(PlayerPrefs.GetInt("xerath_fps", 60));
        SetQuality(PlayerPrefs.GetInt("xerath_quality", QualitySettings.GetQualityLevel()));
    }

    public void SetFPS(int fps)
    {
        Application.targetFrameRate = Mathf.Clamp(fps, 30, 120);
        PlayerPrefs.SetInt("xerath_fps", Application.targetFrameRate);
        PlayerPrefs.Save();
    }

    public void SetQuality(int level)
    {
        int qualityCount = QualitySettings.names.Length;
        if (qualityCount == 0) return;
        int safeLevel = Mathf.Clamp(level, 0, qualityCount - 1);
        QualitySettings.SetQualityLevel(safeLevel, true);
        PlayerPrefs.SetInt("xerath_quality", safeLevel);
        PlayerPrefs.Save();
    }

    public void BatterySaver() => SetFPS(30);
    public void Balanced() => SetFPS(45);
    public void Performance() => SetFPS(60);
    public void Ultra() => SetFPS(90);
    public void Extreme() => SetFPS(120);
}
