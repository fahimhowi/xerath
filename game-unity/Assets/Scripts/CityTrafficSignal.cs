using UnityEngine;

public class CityTrafficSignal : MonoBehaviour
{
    public float phaseDuration = 9f;
    public bool HorizontalGreen { get; private set; } = true;
    float phaseTimer;
    Renderer horizontalLamp;
    Renderer verticalLamp;

    void Awake()
    {
        Transform h = transform.Find("Horizontal Green Lamp");
        Transform v = transform.Find("Vertical Green Lamp");
        if (h) horizontalLamp = h.GetComponent<Renderer>();
        if (v) verticalLamp = v.GetComponent<Renderer>();
        RefreshLamps();
    }

    void Update()
    {
        phaseTimer += Time.deltaTime;
        if (phaseTimer >= Mathf.Max(2f, phaseDuration))
        {
            phaseTimer = 0f;
            HorizontalGreen = !HorizontalGreen;
            RefreshLamps();
        }
    }

    void RefreshLamps()
    {
        if (horizontalLamp) horizontalLamp.material.color = HorizontalGreen ? new Color(0.12f,1f,0.20f) : new Color(0.55f,0.04f,0.03f);
        if (verticalLamp) verticalLamp.material.color = HorizontalGreen ? new Color(0.55f,0.04f,0.03f) : new Color(0.12f,1f,0.20f);
    }
}
