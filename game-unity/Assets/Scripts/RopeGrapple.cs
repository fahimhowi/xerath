using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RopeGrapple : MonoBehaviour
{
    public Camera aimCamera;
    public LineRenderer ropeLine;
    public float maxRange = 38f;
    public float pullAcceleration = 22f;
    public LayerMask grappleMask = ~0;

    Rigidbody body;
    Vector3 anchor;
    bool active;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        if (ropeLine) ropeLine.positionCount = 0;
    }

    public void BeginGrapple()
    {
        Camera cam = aimCamera ? aimCamera : Camera.main;
        if (!cam || !Physics.Raycast(cam.transform.position, cam.transform.forward,
            out RaycastHit hit, maxRange, grappleMask)) return;

        anchor = hit.point;
        active = true;
        if (ropeLine) ropeLine.positionCount = 2;
    }

    public void EndGrapple()
    {
        active = false;
        if (ropeLine) ropeLine.positionCount = 0;
    }

    void FixedUpdate()
    {
        if (!active) return;
        Vector3 delta = anchor - transform.position;
        if (delta.sqrMagnitude > 0.1f)
            body.AddForce(delta.normalized * pullAcceleration, ForceMode.Acceleration);
    }

    void LateUpdate()
    {
        if (active && ropeLine)
        {
            ropeLine.SetPosition(0, transform.position + Vector3.up);
            ropeLine.SetPosition(1, anchor);
        }
    }
}
