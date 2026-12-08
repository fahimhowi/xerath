using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    public Light sun;
    [Range(60f, 1800f)] public float fullCycleSeconds = 600f;
    [Range(0f, 1f)] public float timeOfDay = 0.28f;
    public Gradient skyColor;
    public AnimationCurve sunIntensity = AnimationCurve.EaseInOut(0f, 0.05f, 1f, 1f);

    void Update()
    {
        float cycleDuration = Mathf.Max(1f, fullCycleSeconds);
        timeOfDay = (timeOfDay + Time.deltaTime / cycleDuration) % 1f;
        float daylight = Mathf.Clamp01(Mathf.Sin(timeOfDay * Mathf.PI));

        if (sun)
        {
            sun.transform.rotation = Quaternion.Euler(timeOfDay * 360f - 90f, 25f, 0f);
            sun.intensity = sunIntensity.Evaluate(daylight);
        }

        if (Camera.main && skyColor != null)
            Camera.main.backgroundColor = skyColor.Evaluate(timeOfDay);

        RenderSettings.ambientIntensity = Mathf.Lerp(0.2f, 1f, daylight);
    }
}
