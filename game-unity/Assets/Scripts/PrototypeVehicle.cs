using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PrototypeVehicle : MonoBehaviour
{
    public float driveSpeed = 18f;
    public float reverseSpeed = 7f;
    public float turnSpeed = 82f;
    public float acceleration = 10f;
    public float brakingPower = 24f;
    Rigidbody body;
    Vector2 input;
    float currentSpeed;
    bool braking;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.mass = 900f;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        body.interpolation = RigidbodyInterpolation.Interpolate;
    }

    public void SetInput(Vector2 value) => input = Vector2.ClampMagnitude(value, 1f);
    public void SetBrake(bool value) => braking = value;

    void FixedUpdate()
    {
        float targetSpeed = input.y >= 0 ? input.y * driveSpeed : input.y * reverseSpeed;
        float rate = braking ? brakingPower : acceleration;
        if (braking) targetSpeed = 0f;
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, rate * Time.fixedDeltaTime);
        body.MovePosition(body.position + transform.forward * (currentSpeed * Time.fixedDeltaTime));

        if (Mathf.Abs(currentSpeed) > 0.25f)
        {
            float direction = currentSpeed >= 0 ? 1f : -1f;
            float steering = input.x * turnSpeed * Mathf.Clamp01(Mathf.Abs(currentSpeed) / 5f);
            Quaternion turn = Quaternion.Euler(0, steering * direction * Time.fixedDeltaTime, 0);
            body.MoveRotation(body.rotation * turn);
        }
    }
}