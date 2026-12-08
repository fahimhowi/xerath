using UnityEngine;

public class CityWeatherCycle : MonoBehaviour
{
    public Light sun;
    public ParticleSystem rain;
    public Transform followTarget;
    public float changeEverySeconds = 180f;
    float timer;
    int weatherIndex;

    public bool IsRaining { get { return weatherIndex == 2; } }
    public bool IsCloudy { get { return weatherIndex == 1; } }

    void Start() { ApplyWeather(); }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= changeEverySeconds)
        {
            timer = 0f;
            weatherIndex = (weatherIndex + 1) % 3;
            ApplyWeather();
        }
        if (rain && followTarget)
            rain.transform.position = followTarget.position + Vector3.up * 16f;
    }

    void ApplyWeather()
    {
        bool rainy = weatherIndex == 2;
        bool cloudy = weatherIndex == 1;
        RenderSettings.fogDensity = rainy ? 0.012f : (cloudy ? 0.006f : 0.0035f);
        RenderSettings.fogColor = rainy
            ? new Color(0.36f, 0.42f, 0.49f)
            : (cloudy ? new Color(0.55f, 0.60f, 0.66f) : new Color(0.68f, 0.75f, 0.82f));
        if (sun) sun.intensity = rainy ? 0.55f : (cloudy ? 0.8f : 1.15f);
        if (rain)
        {
            var emission = rain.emission;
            emission.enabled = rainy;
            if (rainy && !rain.isPlaying) rain.Play();
            if (!rainy && rain.isPlaying) rain.Stop();
        }
    }
}
