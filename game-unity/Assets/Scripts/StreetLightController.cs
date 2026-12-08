using UnityEngine;

public class StreetLightController : MonoBehaviour
{
    Light streetLight;
    DayNightCycle dayNight;

    void Start()
    {
        streetLight = GetComponentInChildren<Light>();
        dayNight = FindObjectOfType<DayNightCycle>();
        UpdateLightState();
    }

    void Update()
    {
        UpdateLightState();
    }

    void UpdateLightState()
    {
        if (!streetLight || !dayNight) return;
        float daylight = Mathf.Clamp01(Mathf.Sin(dayNight.timeOfDay * Mathf.PI));
        bool shouldBeOn = daylight < 0.24f;
        if (streetLight.enabled != shouldBeOn)
            streetLight.enabled = shouldBeOn;
    }
}
