using UnityEngine;

public class ProceduralCharacterAnimator : MonoBehaviour
{
    public bool playerControlled;
    public float walkCycleSpeed = 8f;
    Transform leftArm, rightArm, leftLeg, rightLeg;
    Vector3 lastPosition;
    float cycle;
    Material bodyMaterial, skinMaterial, darkMaterial;

    void Start()
    {
        lastPosition = transform.position;
        Color outfit = new Color(0.16f,0.34f,0.68f);
        Renderer rootRenderer = GetComponent<Renderer>();
        if (rootRenderer)
        {
            outfit = rootRenderer.material.color;
            rootRenderer.enabled = false;
        }
        bodyMaterial = MakeMaterial(outfit);
        skinMaterial = MakeMaterial(new Color(0.72f,0.52f,0.38f));
        darkMaterial = MakeMaterial(new Color(0.10f,0.12f,0.16f));
        BuildModel();
    }

    Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        return new Material(shader) { color = color };
    }

    GameObject Part(string name, PrimitiveType shape, Transform parent, Vector3 localPosition, Vector3 scale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(shape);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = scale;
        Renderer renderer = part.GetComponent<Renderer>();
        renderer.material = material;
        Collider collider = part.GetComponent<Collider>();
        if (collider) collider.enabled = false;
        return part;
    }

    Transform Pivot(string name, Vector3 localPosition)
    {
        GameObject pivot = new GameObject(name);
        pivot.transform.SetParent(transform, false);
        pivot.transform.localPosition = localPosition;
        return pivot.transform;
    }

    void BuildModel()
    {
        Part("Character Torso", PrimitiveType.Capsule, transform, new Vector3(0,0.08f,0), new Vector3(0.48f,0.62f,0.30f), bodyMaterial);
        Part("Character Head", PrimitiveType.Sphere, transform, new Vector3(0,0.91f,0), new Vector3(0.34f,0.36f,0.32f), skinMaterial);
        Part("Character Hair", PrimitiveType.Sphere, transform, new Vector3(0,1.04f,-0.025f), new Vector3(0.35f,0.19f,0.34f), darkMaterial);
        leftArm = Pivot("Left Arm Pivot", new Vector3(-0.29f,0.35f,0));
        rightArm = Pivot("Right Arm Pivot", new Vector3(0.29f,0.35f,0));
        Part("Left Arm", PrimitiveType.Capsule, leftArm, new Vector3(0,-0.22f,0), new Vector3(0.15f,0.38f,0.15f), bodyMaterial);
        Part("Right Arm", PrimitiveType.Capsule, rightArm, new Vector3(0,-0.22f,0), new Vector3(0.15f,0.38f,0.15f), bodyMaterial);
        leftLeg = Pivot("Left Leg Pivot", new Vector3(-0.12f,-0.20f,0));
        rightLeg = Pivot("Right Leg Pivot", new Vector3(0.12f,-0.20f,0));
        Part("Left Leg", PrimitiveType.Capsule, leftLeg, new Vector3(0,-0.20f,0), new Vector3(0.17f,0.42f,0.17f), darkMaterial);
        Part("Right Leg", PrimitiveType.Capsule, rightLeg, new Vector3(0,-0.20f,0), new Vector3(0.17f,0.42f,0.17f), darkMaterial);
    }

    void Update()
    {
        Vector3 delta = transform.position - lastPosition;
        delta.y = 0f;
        lastPosition = transform.position;
        float movement = delta.magnitude / Mathf.Max(Time.deltaTime,0.0001f);
        bool walking = movement > 0.12f;
        float amplitude = walking ? Mathf.Clamp(movement / 2.2f,0.25f,1f) : 0.08f;
        cycle += Time.deltaTime * (walking ? walkCycleSpeed : 1.5f);
        float swing = Mathf.Sin(cycle) * 34f * amplitude;
        if (leftLeg) leftLeg.localRotation = Quaternion.Euler(swing,0,0);
        if (rightLeg) rightLeg.localRotation = Quaternion.Euler(-swing,0,0);
        if (leftArm) leftArm.localRotation = Quaternion.Euler(-swing*0.72f,0,0);
        if (rightArm) rightArm.localRotation = Quaternion.Euler(swing*0.72f,0,0);
    }
}