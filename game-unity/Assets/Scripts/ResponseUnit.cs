using UnityEngine;

public class ResponseUnit : MonoBehaviour
{
    public Transform target;
    public float speed = 4f;
    public bool hover;
    void Update()
    {
        if (!target) return;
        Vector3 destination = target.position + (hover ? new Vector3(0,16,-12) : new Vector3(12,0,10));
        Vector3 delta = destination - transform.position;
        if (delta.sqrMagnitude > 1f) transform.position += delta.normalized * speed * Time.deltaTime;
        if (!hover && new Vector3(delta.x,0,delta.z).sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(new Vector3(delta.x,0,delta.z)), Time.deltaTime*2f);
        else transform.Rotate(Vector3.up, 35f*Time.deltaTime, Space.World);
    }
}
