using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 4.2f, -7f);
    public float smooth = 9f;
    public float lookHeight = 1.4f;
    public float yaw;
    public float pitch = 12f;

    public void RotateCamera(Vector2 delta)
    {
        yaw += delta.x * 0.18f;
        pitch = Mathf.Clamp(pitch - delta.y * 0.12f, -5f, 45f);
    }

    void LateUpdate()
    {
        if (!target) return;
        Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desired = target.position + orbit * offset;
        transform.position = Vector3.Lerp(transform.position, desired, smooth * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * lookHeight);
    }
}
