using UnityEngine;

public class NPCWander : MonoBehaviour
{
    public float radius = 12f;
    public float speed = 1.4f;
    public float pauseMin = 1f;
    public float pauseMax = 3.5f;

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
        if (Time.time < pauseUntil) return;
        Vector3 flat = destination - transform.position;
        flat.y = 0f;
        if (flat.magnitude < 0.5f)
        {
            pauseUntil = Time.time + Random.Range(pauseMin, pauseMax);
            ChooseDestination();
            return;
        }
        Vector3 direction = flat.normalized;
        transform.position += direction * speed * Time.deltaTime;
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
