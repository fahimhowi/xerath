using UnityEngine;

public class TrafficVehicle : MonoBehaviour
{
    public bool alongX = true;
    public float speed = 5f;
    public float minBound = -92f;
    public float maxBound = 92f;
    public float laneOffset = 0f;
    Transform[] wheels;
    public CityWeatherCycle weather;
    public CityTrafficSignal signal;
    float baseSpeed;

    void Start()
    {
        baseSpeed = speed;
        wheels = new Transform[4];
        Material rubber = MakeMaterial(new Color(0.045f,0.05f,0.06f));
        int index = 0;
        for (int side=-1;side<=1;side+=2)
        for (int axle=-1;axle<=1;axle+=2)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = "Traffic Wheel";
            wheel.transform.SetParent(transform,false);
            wheel.transform.localPosition = new Vector3(side*0.96f,-0.23f,axle*1.18f);
            wheel.transform.localRotation = Quaternion.Euler(0,0,90);
            wheel.transform.localScale = new Vector3(0.66f,0.16f,0.66f);
            wheel.GetComponent<Renderer>().material = rubber;
            Collider col = wheel.GetComponent<Collider>();
            if (col) col.enabled = false;
            wheels[index++] = wheel.transform;
        }
        AddLamp("Front Lamp L", new Vector3(-0.58f,0.02f,1.87f), new Color(1f,0.88f,0.58f));
        AddLamp("Front Lamp R", new Vector3(0.58f,0.02f,1.87f), new Color(1f,0.88f,0.58f));
        AddLamp("Rear Lamp L", new Vector3(-0.58f,0.02f,-1.87f), new Color(0.72f,0.06f,0.04f));
        AddLamp("Rear Lamp R", new Vector3(0.58f,0.02f,-1.87f), new Color(0.72f,0.06f,0.04f));
    }

    Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        return new Material(shader) { color = color };
    }

    void AddLamp(string lampName, Vector3 localPosition, Color color)
    {
        GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lamp.name = lampName;
        lamp.transform.SetParent(transform,false);
        lamp.transform.localPosition = localPosition;
        lamp.transform.localScale = new Vector3(0.28f,0.12f,0.06f);
        lamp.GetComponent<Renderer>().material = MakeMaterial(color);
        Collider col = lamp.GetComponent<Collider>();
        if (col) col.enabled = false;
    }

    void Update()
    {
        float weatherFactor = weather && weather.IsRaining ? 0.68f : (weather && weather.IsCloudy ? 0.90f : 1f);
        float currentSpeed = baseSpeed * weatherFactor;
        Vector3 p = transform.position;
        bool redForLane = signal && !(alongX ? signal.HorizontalGreen : signal.VerticalGreen);
        float lanePosition = alongX ? p.x : p.z;
        float travelDirection = Mathf.Sign(baseSpeed);
        float stopLine = travelDirection >= 0f ? -10f : 10f;
        bool approachingStopLine = travelDirection >= 0f
            ? lanePosition >= stopLine && lanePosition <= stopLine + 1f
            : lanePosition <= stopLine && lanePosition >= stopLine - 1f;
        if (redForLane && approachingStopLine) currentSpeed = 0f;
        p += (alongX ? Vector3.right : Vector3.forward) * currentSpeed * Time.deltaTime;
        float axis = alongX ? p.x : p.z;
        if (currentSpeed >= 0f && axis > maxBound) axis = minBound;
        else if (currentSpeed < 0f && axis < minBound) axis = maxBound;
        if (alongX) p.x = axis;
        else p.z = axis;
        if (alongX) p.z = laneOffset;
        else p.x = laneOffset;
        transform.position = p;

        float wheelTurn = currentSpeed * 90f * Time.deltaTime;
        if (wheels != null)
            foreach (Transform wheel in wheels)
                if (wheel) wheel.Rotate(Vector3.up,wheelTurn,Space.Self);
    }
}