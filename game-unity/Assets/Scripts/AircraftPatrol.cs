using UnityEngine;

public class AircraftPatrol : MonoBehaviour
{
    public float radius = 22f;
    public float speed = 0.22f;
    public float height = 15f;
    Vector3 center;
    float phase;
    void Start() { center = transform.position; phase = Random.Range(0f, 6.28f); }
    void Update()
    {
        phase += speed * Time.deltaTime;
        transform.position = center + new Vector3(Mathf.Cos(phase)*radius, Mathf.Sin(phase*2f)*1.2f, Mathf.Sin(phase)*radius);
        transform.Rotate(Vector3.up, 70f*Time.deltaTime, Space.World);
    }
}
