using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class XerathPrototypeBuilder
{
    [MenuItem("XERATH/Build First Playable City Scene")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "XerathCityPrototype";
        System.IO.Directory.CreateDirectory("Assets/Scenes");

        RenderSettings.ambientLight = new Color(0.62f, 0.66f, 0.72f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.68f, 0.75f, 0.82f);
        RenderSettings.fogDensity = 0.0035f;

        var sun = new GameObject("Sun Light");
        var light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

        MakeCube("Island Ground", new Vector3(0,-0.6f,0), new Vector3(260,1,260), new Color(0.24f,0.42f,0.27f));
        MakeCube("Main Road", new Vector3(0,-0.05f,0), new Vector3(16,0.12f,220), new Color(0.12f,0.13f,0.15f));
        MakeCube("Cross Road", new Vector3(0,0.02f,0), new Vector3(220,0.13f,14), new Color(0.12f,0.13f,0.15f));
        for (int i=-9;i<=9;i++)
        {
            MakeCube("Road Dash", new Vector3(0,0.10f,i*10), new Vector3(0.22f,0.02f,4.2f), new Color(0.92f,0.84f,0.48f));
            MakeCube("Cross Dash", new Vector3(i*10,0.11f,0), new Vector3(4.2f,0.02f,0.22f), new Color(0.92f,0.84f,0.48f));
        }

        Color[] buildingColors = {
            new Color(0.72f,0.67f,0.56f), new Color(0.42f,0.52f,0.62f),
            new Color(0.70f,0.48f,0.35f), new Color(0.55f,0.58f,0.52f)
        };
        int index = 0;
        for (int z=-4;z<=4;z++)
        for (int side=-1;side<=1;side+=2)
        {
            float height = 8 + ((index*7)%17);
            float bx = side * (15 + (index%2)*9);
            float bz = z * 22;
            MakeCube("City Building " + index, new Vector3(bx,height/2f,bz),
                new Vector3(12 + (index%3)*3,height,14 + (index%2)*4), buildingColors[index%buildingColors.Length]);
            index++;
        }

        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "XERATH Player";
        player.transform.position = new Vector3(-3,1.1f,-10);
        player.GetComponent<Renderer>().material = NewMaterial(new Color(0.12f,0.34f,0.72f));
        var rb = player.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        var motor = player.AddComponent<HeroMotor>();
        var ropeLine = player.AddComponent<LineRenderer>();
        ropeLine.startWidth = 0.075f;
        ropeLine.endWidth = 0.035f;
        ropeLine.material = NewMaterial(new Color(0.95f,0.78f,0.22f));
        var grapple = player.AddComponent<RopeGrapple>();
        grapple.ropeLine = ropeLine;

        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        var camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 65;
        cameraObject.AddComponent<AudioListener>();
        var follow = cameraObject.AddComponent<FollowCamera>();
        follow.target = player.transform;
        motor.cameraPivot = cameraObject.transform;
        grapple.aimCamera = camera;

        var car = MakeCube("Starter Car", new Vector3(7,0.9f,-8), new Vector3(2.2f,1.1f,4.2f), new Color(0.72f,0.12f,0.10f));
        car.AddComponent<Rigidbody>();
        var vehicleDrive = car.AddComponent<PrototypeVehicle>();
        MakeCube("Car Roof", new Vector3(7,1.65f,-8.1f), new Vector3(1.65f,0.55f,2.0f), new Color(0.18f,0.22f,0.26f));

        var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        marker.name = "First Mission Marker";
        marker.transform.position = new Vector3(0,0.35f,24);
        marker.transform.localScale = new Vector3(2.2f,0.35f,2.2f);
        marker.GetComponent<Renderer>().material = NewMaterial(new Color(0.98f,0.72f,0.12f));

        var manager = new GameObject("XERATH Systems");
        manager.AddComponent<GraphicsSettingsManager>();
        var controls = manager.AddComponent<MobileTouchUI>();
        controls.hero = motor;
        controls.rope = grapple;
        controls.vehicle = car.transform;
        controls.vehicleDrive = vehicleDrive;
        controls.followCamera = follow;
        OfflineSave.LoadPlayer(player.transform);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/XerathCityPrototype.unity");
        Debug.Log("XERATH prototype scene created. Open Assets/Scenes/XerathCityPrototype.unity and press Play.");
    }

    static GameObject MakeCube(string name, Vector3 position, Vector3 scale, Color color)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().material = NewMaterial(color);
        return obj;
    }

    static Material NewMaterial(Color color)
    {
        var shader = Shader.Find("Standard");
        if (!shader) shader = Shader.Find("Universal Render Pipeline/Lit");
        var material = new Material(shader);
        material.color = color;
        return material;
    }
}
