using UnityEngine;

public class BoatController : MonoBehaviour
{
    public Transform player;
    public FollowCamera followCamera;
    public float speed = 8f;
    public float turnSpeed = 55f;
    public float boardDistance = 5f;
    bool boarded;
    Vector2 input;
    Vector3 startPosition;
    float bobOffset;

    public bool IsBoarded { get { return boarded; } }

    void Start()
    {
        startPosition = transform.position;
        bobOffset = Random.Range(0f, 6.28f);
    }

    void Update()
    {
        if (!boarded) return;
        float steer = input.x;
        float throttle = input.y;
        transform.Rotate(0f, steer * turnSpeed * Time.deltaTime, 0f);
        transform.position += transform.forward * throttle * speed * Time.deltaTime;
        Vector3 p = transform.position;
        p.y = startPosition.y + Mathf.Sin(Time.time * 1.8f + bobOffset) * 0.12f;
        transform.position = p;
    }

    public void SetInput(Vector2 value) { input = Vector2.ClampMagnitude(value, 1f); }

    public bool TryBoardOrExit()
    {
        if (!player) return false;
        if (boarded)
        {
            boarded = false;
            input = Vector2.zero;
            player.gameObject.SetActive(true);
            Collider playerCollider = player.GetComponent<Collider>();
            if (playerCollider) playerCollider.enabled = true;
            player.position = transform.position - transform.right * 2.2f + Vector3.up * 0.4f;
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb) rb.velocity = Vector3.zero;
            if (followCamera) followCamera.target = player;
            return true;
        }
        if (Vector3.Distance(player.position, transform.position) > boardDistance) return false;
        boarded = true;
        player.gameObject.SetActive(false);
        if (followCamera) followCamera.target = transform;
        return true;
    }
}
