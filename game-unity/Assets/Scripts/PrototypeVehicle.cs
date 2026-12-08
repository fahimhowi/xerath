using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PrototypeVehicle : MonoBehaviour
{
    public float driveSpeed = 13f;
    public float reverseSpeed = 6f;
    public float turnSpeed = 85f;
    Rigidbody body;
    Vector2 input;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.mass = 900f;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        body.interpolation = RigidbodyInterpolation.Interpolate;
    }

    public void SetInput(Vector2 value) => input = Vector2.ClampMagnitude(value, 1f);

    void FixedUpdate()
    {
        float speed = input.y >= 0 ? driveSpeed : reverseSpeed;
        Vector3 delta = transform.forward * (input.y * speed * Time.fixedDeltaTime);
        body.MovePosition(body.position + delta);
        if (Mathf.Abs(input.y) > 0.05f)
        {
            float direction = input.y >= 0 ? 1f : -1f;
            Quaternion turn = Quaternion.Euler(0, input.x * turnSpeed * direction * Time.fixedDeltaTime, 0);
            body.MoveRotation(body.rotation * turn);
        }
    }
}
