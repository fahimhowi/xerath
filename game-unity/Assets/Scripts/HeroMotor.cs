using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class HeroMotor : MonoBehaviour
{
    public Transform cameraPivot;
    public float moveSpeed = 7f;
    public float turnSpeed = 12f;
    public float jumpImpulse = 7f;
    public LayerMask groundMask = ~0;

    Rigidbody body;
    Vector2 moveInput;
    bool jumpQueued;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        body.interpolation = RigidbodyInterpolation.Interpolate;
    }

    public void SetMove(Vector2 value) => moveInput = Vector2.ClampMagnitude(value, 1f);
    public void Jump() => jumpQueued = true;

    bool IsGrounded() =>
        Physics.Raycast(transform.position + Vector3.up * 0.15f, Vector3.down, 1.25f, groundMask);

    void Update()
    {
#if UNITY_EDITOR
        if (moveInput == Vector2.zero)
            moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (Input.GetButtonDown("Jump")) Jump();
#endif
    }

    void FixedUpdate()
    {
        Camera mainCamera = Camera.main;
        Transform cam = cameraPivot ? cameraPivot : (mainCamera ? mainCamera.transform : null);
        if (!cam) { body.velocity = new Vector3(0f, body.velocity.y, 0f); jumpQueued = false; return; }
        Vector3 forward = cam.forward; forward.y = 0; forward.Normalize();
        Vector3 right = cam.right; right.y = 0; right.Normalize();
        Vector3 direction = forward * moveInput.y + right * moveInput.x;
        if (direction.sqrMagnitude > 1f) direction.Normalize();

        Vector3 velocity = body.velocity;
        body.velocity = new Vector3(direction.x * moveSpeed, velocity.y, direction.z * moveSpeed);

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(direction);
            body.MoveRotation(Quaternion.Slerp(body.rotation, target, turnSpeed * Time.fixedDeltaTime));
        }

        if (jumpQueued && IsGrounded())
            body.AddForce(Vector3.up * jumpImpulse, ForceMode.Impulse);
        jumpQueued = false;
    }
}
