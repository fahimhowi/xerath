using UnityEngine;

public class CityTrafficSignal : MonoBehaviour
{
    public float greenDuration = 9f;
    public float yellowDuration = 2f;
    public bool HorizontalGreen { get; private set; } = true;
    public bool VerticalGreen { get; private set; }
    public bool PedestrianWalkAllowed { get { return phase == 2 || phase == 3; } }
    Renderer horizontalGreenLamp, verticalGreenLamp;
    Renderer horizontalYellowLamp, verticalYellowLamp;
    Renderer horizontalRedLamp, verticalRedLamp;
    float timer;
    int phase; // 0 horizontal green, 1 horizontal yellow, 2 vertical green, 3 vertical yellow

    void Awake()
    {
        horizontalGreenLamp = FindLamp("Horizontal Green Lamp");
        verticalGreenLamp = FindLamp("Vertical Green Lamp");
        horizontalYellowLamp = FindLamp("Horizontal Yellow Lamp");
        verticalYellowLamp = FindLamp("Vertical Yellow Lamp");
        horizontalRedLamp = FindLamp("Horizontal Red Lamp");
        verticalRedLamp = FindLamp("Vertical Red Lamp");
        ApplyPhase();
    }

    Renderer FindLamp(string lampName)
    {
        Transform item = transform.Find(lampName);
        return item ? item.GetComponent<Renderer>() : null;
    }

    void Update()
    {
        timer += Time.deltaTime;
        float duration = (phase == 0 || phase == 2) ? Mathf.Max(3f, greenDuration) : Mathf.Max(1f, yellowDuration);
        if (timer >= duration)
        {
            timer = 0f;
            phase = (phase + 1) % 4;
            ApplyPhase();
        }
    }

    void ApplyPhase()
    {
        HorizontalGreen = phase == 0;
        VerticalGreen = phase == 2;
        SetLamp(horizontalGreenLamp, phase == 0, new Color(0.10f,1f,0.18f));
        SetLamp(verticalGreenLamp, phase == 2, new Color(0.10f,1f,0.18f));
        SetLamp(horizontalYellowLamp, phase == 1, new Color(1f,0.72f,0.08f));
        SetLamp(verticalYellowLamp, phase == 3, new Color(1f,0.72f,0.08f));
        SetLamp(horizontalRedLamp, phase == 2 || phase == 3, new Color(1f,0.06f,0.035f));
        SetLamp(verticalRedLamp, phase == 0 || phase == 1, new Color(1f,0.06f,0.035f));
    }

    void SetLamp(Renderer lamp, bool active, Color color)
    {
        if (!lamp) return;
        lamp.material.color = active ? color : new Color(0.16f,0.035f,0.025f);
    }
}
