using UnityEngine;

public class TrafficVehicle : MonoBehaviour
{
    public bool alongX = true;
    public float speed = 5f;
    public float minBound = -92f;
    public float maxBound = 92f;
    public float laneOffset = 0f;

    void Update()
    {
        Vector3 p = transform.position;
        p += (alongX ? Vector3.right : Vector3.forward) * speed * Time.deltaTime;
        float axis = alongX ? p.x : p.z;

        if (speed >= 0f && axis > maxBound) axis = minBound;
        else if (speed < 0f && axis < minBound) axis = maxBound;

        if (alongX) p.x = axis;
        else p.z = axis;
        if (alongX) p.z = laneOffset;
        else p.x = laneOffset;
        transform.position = p;
    }
}
