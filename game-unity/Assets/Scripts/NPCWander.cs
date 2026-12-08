using UnityEngine;

public class NPCWander : MonoBehaviour
{
    public float radius = 12f;
    public float speed = 1.4f;
    public float pauseMin = 1f;
    public float pauseMax = 3.5f;
    public float noticeDistance = 4.5f;
    public Transform player;
    public DayNightCycle dayNight;
    public CityWeatherCycle weather;

    Vector3 centre;
    Vector3 destination;
    float pauseUntil;

    void Start()
    {
        centre = transform.position;
        ChooseDestination();
    }

    void Update()
    {
        if (dayNight)
        {
            float t = dayNight.timeOfDay;
            bool night = t >= 0.82f || t <= 0.18f;
            if (night) { pauseUntil = Mathf.Max(pauseUntil, Time.time + 0.5f); return; }
        }

        if (player)
        {
            Vector3 toPlayer = player.position - transform.position;
            toPlayer.y = 0f;
            if (toPlayer.magnitude <= noticeDistance && toPlayer.sqrMagnitude > 0.01f)
            {
                Quaternion look = Quaternion.LookRotation(toPlayer.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, 5f * Time.deltaTime);
                pauseUntil = Mathf.Max(pauseUntil, Time.time + 0.2f);
                return;
            }
        }

        if (Time.time < pauseUntil) return;
        Vector3 flat = destination - transform.position;
        flat.y = 0f;
        if (flat.magnitude < 0.5f)
        {
            float pauseScale = weather && weather.IsRaining ? 1.7f : 1f;
            pauseUntil = Time.time + Random.Range(pauseMin, pauseMax) * pauseScale;
            ChooseDestination();
            return;
        }
        Vector3 direction = flat.normalized;
        float weatherSpeed = weather && weather.IsRaining ? 0.62f : (weather && weather.IsCloudy ? 0.88f : 1f);
        transform.position += direction * speed * weatherSpeed * Time.deltaTime;
        if (direction.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(direction), 7f * Time.deltaTime);
    }

    void ChooseDestination()
    {
        Vector2 offset = Random.insideUnitCircle * radius;
        destination = centre + new Vector3(offset.x, 0f, offset.y);
    }
}
