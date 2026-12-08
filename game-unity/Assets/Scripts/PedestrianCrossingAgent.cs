using UnityEngine;

public class PedestrianCrossingAgent : MonoBehaviour
{
    public CityTrafficSignal signal;
    public Vector3 pointA;
    public Vector3 pointB;
    public float walkSpeed = 1.25f;
    public float waitAtSide = 1.5f;
    bool movingToB = true;
    bool crossing;
    float waitTimer;

    void Update()
    {
        if (!signal) return;
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }
        if (!crossing)
        {
            if (!signal.PedestrianWalkAllowed) return;
            crossing = true;
        }
        Vector3 destination = movingToB ? pointB : pointA;
        Vector3 flat = destination - transform.position;
        flat.y = 0f;
        if (flat.magnitude <= 0.25f)
        {
            movingToB = !movingToB;
            crossing = false;
            waitTimer = waitAtSide;
            return;
        }
        Vector3 direction = flat.normalized;
        transform.position += direction * walkSpeed * Time.deltaTime;
        transform.rotation = Quaternion.Slerp(transform.rotation,
            Quaternion.LookRotation(direction), 8f * Time.deltaTime);
    }
}
