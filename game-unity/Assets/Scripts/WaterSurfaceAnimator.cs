using UnityEngine;

public class WaterSurfaceAnimator : MonoBehaviour
{
    public float waveHeight = 0.035f;
    public float waveSpeed = 1.2f;
    public float waveOffset = 0f;
    Vector3 basePosition;

    void Start()
    {
        basePosition = transform.position;
        waveOffset = Random.Range(0f, 6.28f);
    }

    void Update()
    {
        Vector3 p = basePosition;
        p.y += Mathf.Sin(Time.time * waveSpeed + waveOffset) * waveHeight;
        transform.position = p;
    }
}
