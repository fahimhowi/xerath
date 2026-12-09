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
        var dayNight = sun.AddComponent<DayNightCycle>();
        dayNight.sun = light;
        var weather = sun.AddComponent<CityWeatherCycle>();
        weather.sun = light;

        MakeCube("Island Ground", new Vector3(0,-0.6f,0), new Vector3(260,1,260), new Color(0.24f,0.42f,0.27f));

        // Surrounding sea and sandy coastline
        Color seaBlue = new Color(0.035f, 0.28f, 0.43f);
        MakeCube("Sea North", new Vector3(0,-0.16f,150), new Vector3(340,0.25f,40), seaBlue);
        MakeCube("Sea South", new Vector3(0,-0.16f,-150), new Vector3(340,0.25f,40), seaBlue);
        MakeCube("Sea East", new Vector3(150,-0.16f,0), new Vector3(40,0.25f,260), seaBlue);
        MakeCube("Sea West", new Vector3(-150,-0.16f,0), new Vector3(40,0.25f,260), seaBlue);
        MakeCube("Sandy North Shore", new Vector3(0,-0.02f,126), new Vector3(260,0.16f,7), new Color(0.72f,0.64f,0.43f));
        MakeCube("Sandy South Shore", new Vector3(0,-0.02f,-126), new Vector3(260,0.16f,7), new Color(0.72f,0.64f,0.43f));
        MakeCube("Sandy East Shore", new Vector3(126,-0.02f,0), new Vector3(7,0.16f,260), new Color(0.72f,0.64f,0.43f));
        MakeCube("Sandy West Shore", new Vector3(-126,-0.02f,0), new Vector3(7,0.16f,260), new Color(0.72f,0.64f,0.43f));

        // A winding river, grassy banks and a road bridge
        MakeCube("River Water", new Vector3(0,0.015f,62), new Vector3(238,0.12f,13), new Color(0.04f,0.36f,0.52f));
        MakeCube("River North Bank", new Vector3(0,0.025f,70), new Vector3(238,0.18f,3), new Color(0.30f,0.40f,0.22f));
        MakeCube("River South Bank", new Vector3(0,0.025f,54), new Vector3(238,0.18f,3), new Color(0.30f,0.40f,0.22f));
        MakeCube("Bridge Deck", new Vector3(0,0.32f,62), new Vector3(16,0.5f,23), new Color(0.34f,0.35f,0.34f));
        MakeCube("Bridge Rail Left", new Vector3(-7.6f,1.0f,62), new Vector3(0.35f,1.1f,22), new Color(0.58f,0.60f,0.58f));
        MakeCube("Bridge Rail Right", new Vector3(7.6f,1.0f,62), new Vector3(0.35f,1.1f,22), new Color(0.58f,0.60f,0.58f));

        // Small working river boat and coastal fishing boat
        MakeBoat("Riverside Motor Boat", new Vector3(-38f,0.45f,62f), 0f);
        MakeBoat("Coastal Fishing Boat", new Vector3(0f,0.45f,-139f), 90f);

        // Unpaved village roads with lighter gravel shoulders
        MakeCube("Village Dirt Road A", new Vector3(-72,0.015f,-82), new Vector3(92,0.10f,7), new Color(0.43f,0.32f,0.20f));
        MakeCube("Village Dirt Road B", new Vector3(92,0.015f,88), new Vector3(7,0.10f,76), new Color(0.43f,0.32f,0.20f));
        MakeCube("Dirt Shoulder A", new Vector3(-72,0.0f,-87), new Vector3(96,0.08f,1.2f), new Color(0.58f,0.48f,0.32f));
        MakeCube("Dirt Shoulder B", new Vector3(-72,0.0f,-77), new Vector3(96,0.08f,1.2f), new Color(0.58f,0.48f,0.32f));

        // Distant mountain ranges around the island: layered rocky slopes and pale peaks.
        MakeMountain("Northern Mountain Range", new Vector3(-82f,0f,72f), 1.0f);
        MakeMountain("Eastern Mountain Range", new Vector3(91f,0f,28f), 0.88f);
        MakeMountain("Western Mountain Range", new Vector3(-96f,0f,-18f), 0.82f);
        MakeMountain("Southern Coastal Mountain", new Vector3(58f,0f,-101f), 0.72f);

        // Trees, palms and roadside greenery
        for (int i=0;i<18;i++)
        {
            float x = -112f + i*13f;
            MakeTree("Coastal Tree " + i, new Vector3(x,0,-111f + (i%3)*5f), 1.0f + (i%4)*0.12f);
            MakeTree("North Tree " + i, new Vector3(x,0,108f - (i%4)*4f), 0.9f + (i%3)*0.16f);
        }
        for (int i=0;i<12;i++)
        {
            float z = -95f + i*17f;
            MakeTree("East Palm " + i, new Vector3(108f-(i%3)*4f,0,z), 1.1f);
            MakeTree("West Palm " + i, new Vector3(-108f+(i%2)*4f,0,z), 1.0f);
        }
        for (int i=0;i<10;i++)
        {
            float x = -105f + i*22f;
            MakeTree("Riverbank Tree " + i, new Vector3(x,0,77f+(i%2)*3f), 0.85f);
        }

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
            float buildingWidth = 12 + (index%3)*3;
            float buildingDepth = 14 + (index%2)*4;
            MakeCube("City Building " + index, new Vector3(bx,height/2f,bz),
                new Vector3(buildingWidth,height,buildingDepth), buildingColors[index%buildingColors.Length]);
            DecorateBuilding("City Building " + index, bx, bz, buildingWidth, buildingDepth, height);
            index++;
        }

        // Street furniture and road lighting
        for (int i=-4;i<=4;i++)
        {
            MakeStreetLight("Main Street Lamp A " + i, new Vector3(-10.5f,0,i*24f));
            MakeStreetLight("Main Street Lamp B " + i, new Vector3(10.5f,0,i*24f));
        }
        for (int i=-3;i<=3;i++)
        {
            MakeStreetLight("Cross Street Lamp A " + i, new Vector3(i*28f,0,-9.5f));
            MakeStreetLight("Cross Street Lamp B " + i, new Vector3(i*28f,0,9.5f));
        }
        MakeBench("Riverside Bench A", new Vector3(-24,0,68), 90f);
        MakeBench("Riverside Bench B", new Vector3(28,0,68), 90f);
        MakeBench("Coastal Bench", new Vector3(0,0,-116), 0f);

        // Airport district, runway, terminal, hangar and helipad
        MakeCube("Airport Runway", new Vector3(72,0.04f,-76), new Vector3(112,0.16f,15), new Color(0.16f,0.17f,0.18f));
        for (int i=-5;i<=5;i++)
            MakeCube("Runway Center Mark " + i, new Vector3(72+i*9,0.14f,-76), new Vector3(4.2f,0.025f,0.22f), Color.white);
        MakeCube("Airport Terminal", new Vector3(94,2.2f,-48), new Vector3(24,4.4f,13), new Color(0.62f,0.69f,0.72f));
        MakeCube("Aircraft Hangar", new Vector3(37,3.4f,-48), new Vector3(22,6.8f,18), new Color(0.46f,0.50f,0.53f));
        MakeCube("Airport Apron", new Vector3(68,0.02f,-53), new Vector3(75,0.12f,22), new Color(0.31f,0.33f,0.34f));
        MakeCube("Helipad", new Vector3(22,0.08f,-60), new Vector3(17,0.18f,17), new Color(0.22f,0.24f,0.25f));
        MakeCube("Helipad H", new Vector3(22,0.19f,-60), new Vector3(5,0.025f,0.8f), Color.white);
        MakeAircraft("XERATH Passenger Plane", new Vector3(72,1.5f,-53), false);
        MakeAircraft("Airport Helicopter", new Vector3(22,3f,-60), true);

        var airportCheckin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        airportCheckin.name = "Airport Mission Check-in";
        airportCheckin.transform.position = new Vector3(94,0.3f,-38);
        airportCheckin.transform.localScale = new Vector3(2.4f,0.3f,2.4f);
        airportCheckin.GetComponent<Renderer>().material = NewMaterial(new Color(0.15f,0.78f,0.92f));
        var airportMission = airportCheckin.AddComponent<WorldActionTarget>();
        airportMission.actionType = WorldActionTarget.ActionType.VisitAirport;
        airportMission.displayName = "AIRPORT CHECK-IN";

        // Optional side mission: collect a river parcel and deliver it near the corner shop
        var riverParcel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        riverParcel.name = "River Parcel Pickup";
        riverParcel.transform.position = new Vector3(-31f,0.35f,53f);
        riverParcel.transform.localScale = new Vector3(1.8f,0.35f,1.8f);
        riverParcel.GetComponent<Renderer>().material = NewMaterial(new Color(0.10f,0.82f,0.90f));
        var parcelStartAction = riverParcel.AddComponent<WorldActionTarget>();
        parcelStartAction.actionType = WorldActionTarget.ActionType.StartRiverDelivery;
        parcelStartAction.displayName = "ACCEPT RIVER DELIVERY";

        var parcelDrop = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        parcelDrop.name = "River Parcel Drop-off";
        parcelDrop.transform.position = new Vector3(-2f,0.35f,-16f);
        parcelDrop.transform.localScale = new Vector3(1.8f,0.35f,1.8f);
        parcelDrop.GetComponent<Renderer>().material = NewMaterial(new Color(0.20f,0.88f,0.42f));
        var parcelFinishAction = parcelDrop.AddComponent<WorldActionTarget>();
        parcelFinishAction.actionType = WorldActionTarget.ActionType.FinishRiverDelivery;
        parcelFinishAction.displayName = "DELIVER RIVER PARCEL";

        CreateDistrict("Airport", new Vector3(72,0,-58), new Vector3(120,10,62));
        CreateDistrict("Downtown", new Vector3(0,0,0), new Vector3(72,8,72));
        CreateDistrict("Riverside", new Vector3(0,0,76), new Vector3(225,8,30));
        CreateDistrict("Village Outskirts", new Vector3(-76,0,-80), new Vector3(92,8,82));
        CreateDistrict("Coastal Highway", new Vector3(0,0,-112), new Vector3(230,8,22));

        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "XERATH Player";
        player.transform.position = new Vector3(-3,1.1f,-10);
        player.GetComponent<Renderer>().material = NewMaterial(new Color(0.12f,0.34f,0.72f));
        var rb = player.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        var motor = player.AddComponent<HeroMotor>();
        player.AddComponent<ProceduralCharacterAnimator>().playerControlled = true;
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
        MakeParkedCar("Parked Blue Car", new Vector3(24,0.8f,-22), new Color(0.10f,0.28f,0.68f));
        MakeParkedCar("Parked White Van", new Vector3(-24,1.0f,18), new Color(0.78f,0.80f,0.77f));
        MakeParkedCar("Village Green Jeep", new Vector3(-82,0.8f,-82), new Color(0.20f,0.38f,0.20f));
        MakeParkedCar("Coastal Taxi", new Vector3(42,0.8f,18), new Color(0.88f,0.68f,0.12f));
        MakeParkedCar("Riverside Pickup", new Vector3(-42,0.85f,72), new Color(0.30f,0.38f,0.42f));
        MakeParkedCar("Airport Service Van", new Vector3(106,0.85f,-60), new Color(0.82f,0.84f,0.80f));
        MakeCube("City Bus", new Vector3(-55,1.35f,5), new Vector3(3.1f,2.6f,8.5f), new Color(0.72f,0.58f,0.16f));
        MakeCube("Delivery Truck", new Vector3(56,1.35f,12), new Vector3(2.8f,2.6f,7.0f), new Color(0.48f,0.56f,0.62f));

        // Central traffic signal: horizontal and vertical road phases alternate.
        var trafficSignal = new GameObject("Downtown Traffic Signal Controller");
        trafficSignal.transform.position = new Vector3(0f,0f,0f);
        trafficSignal.AddComponent<CityTrafficSignal>();
        MakeTrafficSignalPole("North Traffic Signal", new Vector3(-9f,0f, -9f), trafficSignal.transform, true);
        MakeTrafficSignalPole("South Traffic Signal", new Vector3(9f,0f, 9f), trafficSignal.transform, false);

        // Moving traffic on the paved city roads
        for (int i=0;i<4;i++)
            MakeTrafficCar("City Traffic East " + i, new Vector3(-88f+i*42f,0.75f,-4.2f), true, 5.2f+i*0.35f, -92f, 92f, -4.2f, new Color(0.16f+0.12f*i,0.24f,0.62f-0.08f*i));
        for (int i=0;i<3;i++)
            MakeTrafficCar("City Traffic West " + i, new Vector3(88f-i*55f,0.75f,4.2f), true, -4.8f-i*0.3f, -92f, 92f, 4.2f, new Color(0.62f,0.22f+0.1f*i,0.12f));
        for (int i=0;i<3;i++)
            MakeTrafficCar("Main Road Traffic " + i, new Vector3(4.2f,0.75f,-88f+i*72f), false, 4.5f+i*0.4f, -102f, 102f, 4.2f, new Color(0.72f,0.68f,0.55f));
        for (int i=0;i<3;i++)
            MakeTrafficCar("Main Road Traffic Reverse " + i, new Vector3(-4.2f,0.75f,88f-i*72f), false, -4.2f-i*0.3f, -102f, 102f, -4.2f, new Color(0.22f,0.48f,0.32f));

        foreach (var trafficCar in UnityEngine.Object.FindObjectsOfType<TrafficVehicle>())
        {
            trafficCar.weather = weather;
            trafficCar.signal = trafficSignal.GetComponent<CityTrafficSignal>();
        }

        // Signal-aware pedestrian crossings on both sides of the downtown intersection.
        for (int crossing=0;crossing<2;crossing++)
        {
            float crossingX = crossing==0 ? -9.5f : 9.5f;
            for (int stripe=0;stripe<7;stripe++)
                MakeCube("Crosswalk Stripe "+crossing+" "+stripe,
                    new Vector3(crossingX,0.13f,-6f+stripe*2f), new Vector3(1.1f,0.025f,0.85f), Color.white);
            var crossingNpc = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            crossingNpc.name = "Crosswalk Pedestrian "+crossing;
            crossingNpc.transform.position = new Vector3(crossingX,1.1f,-7f);
            crossingNpc.GetComponent<Renderer>().material = NewMaterial(new Color(0.72f,0.42f,0.18f));
            var crossingAgent = crossingNpc.AddComponent<PedestrianCrossingAgent>();
            crossingAgent.signal = trafficSignal.GetComponent<CityTrafficSignal>();
            crossingAgent.pointA = new Vector3(crossingX,1.1f,-7f);
            crossingAgent.pointB = new Vector3(crossingX,1.1f,7f);
            crossingAgent.walkSpeed = 1.5f;
            crossingNpc.AddComponent<ProceduralCharacterAnimator>();
        }

        // Pedestrians walking around sidewalks and neighbourhood blocks
        Vector3[] pedestrianSpawns = {
            new Vector3(13f,1.1f,-35f), new Vector3(-14f,1.1f,38f),
            new Vector3(32f,1.1f,26f), new Vector3(-34f,1.1f,-28f),
            new Vector3(48f,1.1f,-42f), new Vector3(-58f,1.1f,18f)
        };
        for (int i=0;i<pedestrianSpawns.Length;i++)
        {
            var pedestrian = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            pedestrian.name = "City Pedestrian " + (i+1);
            pedestrian.transform.position = pedestrianSpawns[i];
            pedestrian.GetComponent<Renderer>().material = NewMaterial(
                new Color(0.25f + 0.1f*(i%3), 0.32f + 0.08f*(i%2), 0.42f + 0.06f*(i%3)));
            var wander = pedestrian.AddComponent<NPCWander>();
            wander.radius = 9f;
            wander.speed = 1.1f + 0.15f*(i%3);
            wander.player = player.transform;
            wander.dayNight = dayNight;
            wander.weather = weather;
            pedestrian.AddComponent<ProceduralCharacterAnimator>();
            var localNpc = pedestrian.AddComponent<PrototypeNPC>();
            localNpc.characterName = new string[] { "Mina", "Arif", "Nila", "Hasan", "Tania", "Rokon" }[i];
            string[][] npcLines = {
                new string[] { "Hi! The downtown shops are just across the main road.", "Traffic gets busy around the central crossing.", "The city looks beautiful after sunset." },
                new string[] { "I like walking beside the river.", "You can find a motor boat near the bridge.", "The village road leads towards the green outskirts." },
                new string[] { "The airport is beyond the eastern district.", "Look for the runway and the passenger terminal.", "The coastal road is a nice place to explore." },
                new string[] { "Have you visited the corner shop?", "You can earn coins by completing small tasks.", "Remember to save your progress." },
                new string[] { "The coast is quiet in the morning.", "There is a fishing boat near the shore.", "Watch the weather while you travel." },
                new string[] { "Welcome to Xerath!", "The city has five different districts to discover.", "Try talking to Rafi if you need a mission." }
            };
            localNpc.dialogue = npcLines[i];
        }


        // Non-graphic practice yard targets for the melee tutorial.
        for (int i=0;i<3;i++)
        {
            var dummy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            dummy.name = "Practice Dummy " + (i+1);
            dummy.transform.position = new Vector3(-72f + i*5f,1.1f,28f);
            dummy.GetComponent<Renderer>().material = NewMaterial(new Color(0.72f,0.42f,0.18f));
            dummy.AddComponent<CombatTarget>();
        }

        var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        marker.name = "First Mission Marker";
        marker.transform.position = new Vector3(0,0.35f,24);
        marker.transform.localScale = new Vector3(2.2f,0.35f,2.2f);
        marker.GetComponent<Renderer>().material = NewMaterial(new Color(0.98f,0.72f,0.12f));
        var missionStart = marker.AddComponent<WorldActionTarget>();
        missionStart.actionType = WorldActionTarget.ActionType.StartMission;
        missionStart.displayName = "START MISSION";

        var guide = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        guide.name = "City Guide Rafi";
        guide.transform.position = new Vector3(-45,1.1f,35);
        guide.GetComponent<Renderer>().material = NewMaterial(new Color(0.12f,0.62f,0.42f));
        var guideNpc = guide.AddComponent<PrototypeNPC>();
        guideNpc.characterName = "Rafi";
        guideNpc.dialogue = new string[] {
            "Hey! I'm Rafi, your guide around Xerath City.",
            "First, explore the city and meet the locals. The golden marker starts your first mission.",
            "After you finish the first task, come back to me. I'll show you the way to the airport.",
            "The river and coastline are worth exploring too. You can board a boat near the water."
        };
        guide.AddComponent<ProceduralCharacterAnimator>();

        var finishMarker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        finishMarker.name = "Guide Mission Finish";
        finishMarker.transform.position = new Vector3(-48,0.25f,35);
        finishMarker.transform.localScale = new Vector3(1.8f,0.25f,1.8f);
        finishMarker.GetComponent<Renderer>().material = NewMaterial(new Color(0.20f,0.85f,0.45f));
        var finishAction = finishMarker.AddComponent<WorldActionTarget>();
        finishAction.actionType = WorldActionTarget.ActionType.FinishMission;
        finishAction.displayName = "COMPLETE MISSION";

        var shop = GameObject.CreatePrimitive(PrimitiveType.Cube);
        shop.name = "Xerath Corner Shop";
        shop.transform.position = new Vector3(-8,1.5f,-8);
        shop.transform.localScale = new Vector3(5,3,5);
        shop.GetComponent<Renderer>().material = NewMaterial(new Color(0.78f,0.55f,0.18f));
        MakeCube("Shop Roof Awning", new Vector3(-8,3.15f,-8), new Vector3(5.8f,0.28f,5.8f), new Color(0.72f,0.12f,0.10f));
        MakeCube("Shop Sign Board", new Vector3(-8,2.45f,-5.42f), new Vector3(3.8f,0.75f,0.12f), new Color(0.12f,0.32f,0.20f));
        MakeCube("Shop Door", new Vector3(-8,1.0f,-5.42f), new Vector3(1.15f,2.0f,0.12f), new Color(0.24f,0.15f,0.09f));
        for(int window=-1;window<=1;window+=2)
            MakeCube("Shop Display Window "+window, new Vector3(-8+window*1.55f,1.65f,-5.40f), new Vector3(1.05f,1.0f,0.10f), new Color(0.16f,0.34f,0.42f));
        var shopAction = shop.AddComponent<WorldActionTarget>();
        shopAction.actionType = WorldActionTarget.ActionType.Shop;
        shopAction.displayName = "COLLECT 10 COINS";
        shopAction.shopReward = 10;

        MakeCube("House Exterior", new Vector3(15,1.5f,-18), new Vector3(10,3,9), new Color(0.68f,0.62f,0.52f));
        MakeCube("House Roof", new Vector3(15,3.35f,-18), new Vector3(11,0.45f,10), new Color(0.38f,0.18f,0.12f));
        MakeCube("House Front Window L", new Vector3(12.2f,1.9f,-13.43f), new Vector3(1.5f,1.1f,0.12f), new Color(0.16f,0.30f,0.38f));
        MakeCube("House Front Window R", new Vector3(17.8f,1.9f,-13.43f), new Vector3(1.5f,1.1f,0.12f), new Color(0.16f,0.30f,0.38f));
        MakeCube("House Interior Floor", new Vector3(80,-0.05f,80), new Vector3(16,0.2f,14), new Color(0.56f,0.43f,0.31f));
        MakeCube("Interior Bed", new Vector3(76,0.65f,83), new Vector3(3.2f,0.7f,4.2f), new Color(0.40f,0.24f,0.18f));
        MakeCube("Interior Bed Pillow", new Vector3(76,1.08f,84.4f), new Vector3(2.2f,0.18f,0.8f), new Color(0.78f,0.76f,0.68f));
        MakeCube("Interior Table", new Vector3(84,0.9f,78), new Vector3(2.4f,0.16f,1.5f), new Color(0.30f,0.18f,0.10f));
        MakeCube("Interior Table Leg A", new Vector3(83.1f,0.42f,77.5f), new Vector3(0.14f,0.85f,0.14f), new Color(0.20f,0.14f,0.09f));
        MakeCube("Interior Table Leg B", new Vector3(84.9f,0.42f,77.5f), new Vector3(0.14f,0.85f,0.14f), new Color(0.20f,0.14f,0.09f));
        MakeCube("Interior Back Wall", new Vector3(80,2.2f,87), new Vector3(16,4.5f,0.4f), new Color(0.78f,0.73f,0.62f));
        MakeCube("Interior Left Wall", new Vector3(72,2.2f,80), new Vector3(0.4f,4.5f,14), new Color(0.78f,0.73f,0.62f));
        MakeCube("Interior Right Wall", new Vector3(88,2.2f,80), new Vector3(0.4f,4.5f,14), new Color(0.78f,0.73f,0.62f));
        var enterPoint = new GameObject("House Entry Point");
        enterPoint.transform.position = new Vector3(80,1.1f,80);
        var exitPoint = new GameObject("House Exit Point");
        exitPoint.transform.position = new Vector3(15,1.1f,-12);
        var houseDoor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        houseDoor.name = "House Door";
        houseDoor.transform.position = new Vector3(15,1.1f,-12);
        houseDoor.transform.localScale = new Vector3(2,2.2f,0.25f);
        houseDoor.GetComponent<Renderer>().material = NewMaterial(new Color(0.32f,0.18f,0.10f));
        var enterAction = houseDoor.AddComponent<WorldActionTarget>();
        enterAction.actionType = WorldActionTarget.ActionType.EnterInterior;
        enterAction.displayName = "ENTER HOUSE";
        enterAction.destination = enterPoint.transform;
        var exitDoor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        exitDoor.name = "Interior Exit";
        exitDoor.transform.position = new Vector3(80,1.1f,74);
        exitDoor.transform.localScale = new Vector3(2,2.2f,0.25f);
        exitDoor.GetComponent<Renderer>().material = NewMaterial(new Color(0.32f,0.18f,0.10f));
        var exitAction = exitDoor.AddComponent<WorldActionTarget>();
        exitAction.actionType = WorldActionTarget.ActionType.ExitInterior;
        exitAction.displayName = "EXIT HOUSE";
        exitAction.destination = exitPoint.transform;

        var rainObject = new GameObject("Rain Particles");
        var rainParticles = rainObject.AddComponent<ParticleSystem>();
        var rainMain = rainParticles.main;
        rainMain.loop = true;
        rainMain.startLifetime = 1.4f;
        rainMain.startSpeed = 18f;
        rainMain.startSize = 0.045f;
        rainMain.maxParticles = 2400;
        rainMain.simulationSpace = ParticleSystemSimulationSpace.World;
        var rainEmission = rainParticles.emission;
        rainEmission.rateOverTime = 900f;
        var rainShape = rainParticles.shape;
        rainShape.shapeType = ParticleSystemShapeType.Box;
        rainShape.scale = new Vector3(55f, 1f, 55f);
        rainParticles.Stop();
        weather.rain = rainParticles;

        var manager = new GameObject("XERATH Systems");
        manager.AddComponent<GraphicsSettingsManager>();
        var wanted = manager.AddComponent<WantedSystem>();
        wanted.player = player.transform;
        manager.AddComponent<LifeSystem>();
        var combat = manager.AddComponent<CombatSystem>();
        combat.player = player.transform;
        var controls = manager.AddComponent<MobileTouchUI>();
        controls.combat = combat;
        var aircraftController = manager.AddComponent<ArcadeAircraftController>();
        aircraftController.player = player.transform;
        aircraftController.hero = motor;
        aircraftController.followCamera = follow;
        var boats = UnityEngine.Object.FindObjectsOfType<BoatController>();
        foreach (var boat in boats)
        {
            boat.player = player.transform;
            boat.followCamera = follow;
        }
        controls.aircraftController = aircraftController;
        controls.boats = boats;
        controls.hero = motor;
        controls.rope = grapple;
        controls.vehicle = car.transform;
        controls.vehicleDrive = vehicleDrive;
        controls.followCamera = follow;
        var worldUI = manager.AddComponent<WorldGameplayUI>();
        worldUI.player = player.transform;
        weather.followTarget = player.transform;
        OfflineSave.LoadPlayer(player.transform);

        const string scenePath = "Assets/Scenes/XerathCityPrototype.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(scenePath, true)
        };
        Debug.Log("XERATH prototype scene created and added to Build Settings: " + scenePath);
    }




    static void MakeBoat(string name, Vector3 position, float rotation)
    {
        var root = new GameObject(name);
        root.transform.position = position;
        root.transform.rotation = Quaternion.Euler(0f,rotation,0f);
        MakeBoatPart(root.transform,name+" Hull",Vector3.zero,new Vector3(2.5f,0.65f,6.2f),new Color(0.34f,0.19f,0.10f));
        MakeBoatPart(root.transform,name+" Deck",new Vector3(0,0.38f,0),new Vector3(2.25f,0.16f,5.4f),new Color(0.62f,0.43f,0.22f));
        MakeBoatPart(root.transform,name+" Cabin",new Vector3(0,0.95f,-0.45f),new Vector3(1.55f,1.0f,1.75f),new Color(0.78f,0.78f,0.68f));
        MakeBoatPart(root.transform,name+" Cabin Glass",new Vector3(0,1.02f,0.48f),new Vector3(1.25f,0.62f,0.08f),new Color(0.12f,0.32f,0.42f));
        MakeBoatPart(root.transform,name+" Bow",new Vector3(0,0.20f,3.05f),new Vector3(1.8f,0.35f,0.45f),new Color(0.30f,0.16f,0.08f));
        MakeBoatPart(root.transform,name+" Seat",new Vector3(0,0.62f,-2.0f),new Vector3(1.25f,0.25f,0.55f),new Color(0.18f,0.16f,0.14f));
        root.AddComponent<BoatController>();
    }

    static void MakeBoatPart(Transform parent, string name, Vector3 localPosition, Vector3 scale, Color color)
    {
        var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent,false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().material = NewMaterial(color);
    }

    static void DecorateBuilding(string name, float x, float z, float width, float depth, float height)
    {
        Material glass = NewMaterial(new Color(0.16f,0.28f,0.36f));
        Material trim = NewMaterial(new Color(0.83f,0.78f,0.62f));
        int floors = Mathf.Max(1, Mathf.FloorToInt(height/3.2f));
        int columns = Mathf.Max(2, Mathf.FloorToInt(width/3.2f));
        for (int floor=0; floor<floors; floor++)
        for (int col=0; col<columns; col++)
        {
            float wx = x - width*0.5f + (col+0.5f)*width/columns;
            float wy = 1.7f + floor*3.1f;
            float wz = z + depth*0.5f + 0.07f;
            MakeCube(name+" Window "+floor+" "+col, new Vector3(wx,wy,wz),
                new Vector3(1.05f,1.25f,0.10f), glass.color);
            MakeCube(name+" Window Sill "+floor+" "+col, new Vector3(wx,wy-0.68f,wz+0.04f),
                new Vector3(1.2f,0.10f,0.18f), trim.color);
        }
        MakeCube(name+" Roof Edge", new Vector3(x,height+0.12f,z),
            new Vector3(width+0.35f,0.24f,depth+0.35f), trim.color);
    }

    static void MakeStreetLight(string name, Vector3 position)
    {
        var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = name+" Pole";
        pole.transform.position = position + new Vector3(0,3.1f,0);
        pole.transform.localScale = new Vector3(0.16f,3.1f,0.16f);
        pole.GetComponent<Renderer>().material = NewMaterial(new Color(0.20f,0.22f,0.24f));
        var arm = MakeCube(name+" Arm", position+new Vector3(0.65f,5.9f,0), new Vector3(1.4f,0.12f,0.14f), new Color(0.20f,0.22f,0.24f));
        var lamp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        lamp.name = name+" Lamp";
        lamp.transform.position = position+new Vector3(1.25f,5.82f,0);
        lamp.transform.localScale = Vector3.one*0.34f;
        lamp.GetComponent<Renderer>().material = NewMaterial(new Color(1f,0.83f,0.48f));
        var light = lamp.AddComponent<Light>();
        light.type = LightType.Point;
        light.range = 10f;
        light.intensity = 0.75f;
        light.color = new Color(1f,0.82f,0.58f);
        lamp.AddComponent<StreetLightController>();
    }

    static void MakeBench(string name, Vector3 position, float rotation)
    {
        var root = new GameObject(name);
        root.transform.position = position;
        root.transform.rotation = Quaternion.Euler(0,rotation,0);
        var seat = MakeCube(name+" Seat", position+Vector3.up*0.55f, new Vector3(2.2f,0.16f,0.65f), new Color(0.42f,0.24f,0.12f));
        seat.transform.SetParent(root.transform,true);
        var back = MakeCube(name+" Back", position+new Vector3(0,1.05f,-0.25f), new Vector3(2.2f,0.85f,0.14f), new Color(0.42f,0.24f,0.12f));
        back.transform.SetParent(root.transform,true);
        for(int side=-1;side<=1;side+=2)
        {
            var leg=MakeCube(name+" Leg "+side,position+new Vector3(side*0.82f,0.27f,0),new Vector3(0.12f,0.55f,0.45f),new Color(0.18f,0.19f,0.20f));
            leg.transform.SetParent(root.transform,true);
        }
    }

    static void MakeAircraft(string name, Vector3 position, bool helicopter)
    {
        var root = new GameObject(name);
        root.transform.position = position;
        var body = MakeCube(name + " Fuselage", position, helicopter ? new Vector3(1.2f,0.8f,3.0f) : new Vector3(2.3f,1.2f,8.5f), new Color(0.72f,0.74f,0.76f));
        body.transform.SetParent(root.transform, true);
        var wing = MakeCube(name + " Wing", position + new Vector3(0,0.15f,0), helicopter ? new Vector3(4.5f,0.12f,0.55f) : new Vector3(12f,0.18f,1.5f), new Color(0.55f,0.58f,0.60f));
        wing.transform.SetParent(root.transform, true);
        if (helicopter)
        {
            var rotor = MakeCube(name + " Rotor", position + new Vector3(0,0.75f,0), new Vector3(5f,0.08f,0.16f), Color.black);
            rotor.transform.SetParent(root.transform, true);
        }
        else
        {
            var tail = MakeCube(name + " Tail", position + new Vector3(0,0.8f,-3.2f), new Vector3(0.25f,1.2f,1.1f), new Color(0.42f,0.46f,0.50f));
            tail.transform.SetParent(root.transform, true);
        }
        foreach (var col in root.GetComponentsInChildren<Collider>()) col.enabled = false;
        var patrol = root.AddComponent<AircraftPatrol>();
        patrol.radius = helicopter ? 7f : 13f;
        patrol.speed = helicopter ? 0.14f : 0.08f;
    }

    static void CreateDistrict(string name, Vector3 position, Vector3 size)
    {
        var zone = new GameObject("District Zone - " + name);
        zone.transform.position = position;
        var trigger = zone.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = size;
        var district = zone.AddComponent<DistrictZone>();
        district.districtName = name;
    }

    static void MakeTrafficSignalPole(string name, Vector3 position, Transform controller, bool horizontal)
    {
        var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = name+" Pole";
        pole.transform.position = position + new Vector3(0f,2.2f,0f);
        pole.transform.localScale = new Vector3(0.16f,2.2f,0.16f);
        pole.GetComponent<Renderer>().material = NewMaterial(new Color(0.18f,0.19f,0.20f));
        var housing = MakeCube(name+" Housing", position+new Vector3(0f,4.3f,0f), new Vector3(0.62f,1.55f,0.48f), new Color(0.08f,0.09f,0.10f));
        housing.transform.SetParent(controller,true);
        var lamp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        lamp.name = horizontal ? "Horizontal Green Lamp" : "Vertical Green Lamp";
        lamp.transform.position = position+new Vector3(0f,4.65f,0.27f);
        lamp.transform.localScale = Vector3.one*0.32f;
        lamp.GetComponent<Renderer>().material = NewMaterial(new Color(0.12f,1f,0.20f));
        lamp.transform.SetParent(controller,true);
        var yellow = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        yellow.name = horizontal ? "Horizontal Yellow Lamp" : "Vertical Yellow Lamp";
        yellow.transform.position = position+new Vector3(0f,4.0f,0.27f);
        yellow.transform.localScale = Vector3.one*0.32f;
        yellow.GetComponent<Renderer>().material = NewMaterial(new Color(0.16f,0.035f,0.025f));
        yellow.transform.SetParent(controller,true);
        var red = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        red.name = horizontal ? "Horizontal Red Lamp" : "Vertical Red Lamp";
        red.transform.position = position+new Vector3(0f,3.35f,0.27f);
        red.transform.localScale = Vector3.one*0.32f;
        red.GetComponent<Renderer>().material = NewMaterial(new Color(1f,0.06f,0.035f));
        red.transform.SetParent(controller,true);
        foreach (var col in housing.GetComponentsInChildren<Collider>()) col.enabled = false;
        foreach (var col in lamp.GetComponentsInChildren<Collider>()) col.enabled = false;
        foreach (var col in yellow.GetComponentsInChildren<Collider>()) col.enabled = false;
        foreach (var col in red.GetComponentsInChildren<Collider>()) col.enabled = false;
    }

    static void MakeTrafficCar(string name, Vector3 position, bool alongX, float speed,
        float minBound, float maxBound, float laneOffset, Color bodyColor)
    {
        var car = MakeCube(name, position, new Vector3(1.9f,0.75f,3.7f), bodyColor);
        var cabin = MakeCube(name + " Cabin", position + new Vector3(0f,0.53f,-0.12f),
            new Vector3(1.48f,0.58f,1.85f), new Color(0.13f,0.18f,0.22f));
        cabin.transform.SetParent(car.transform, true);
        var traffic = car.AddComponent<TrafficVehicle>();
        traffic.alongX = alongX;
        traffic.speed = speed;
        traffic.minBound = minBound;
        traffic.maxBound = maxBound;
        traffic.laneOffset = laneOffset;
        car.transform.rotation = alongX
            ? (speed >= 0 ? Quaternion.Euler(0f,90f,0f) : Quaternion.Euler(0f,-90f,0f))
            : (speed >= 0 ? Quaternion.identity : Quaternion.Euler(0f,180f,0f));
    }

    static void MakeParkedCar(string name, Vector3 position, Color bodyColor)
    {
        var body = MakeCube(name + " Body", position, new Vector3(2.1f,0.85f,4.0f), bodyColor);
        var roof = MakeCube(name + " Cabin", position + new Vector3(0,0.62f,-0.15f),
            new Vector3(1.65f,0.62f,2.05f), new Color(0.16f,0.21f,0.25f));
        for (int side=-1; side<=1; side+=2)
        for (int axle=-1; axle<=1; axle+=2)
        {
            var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = name + " Wheel";
            wheel.transform.position = position + new Vector3(side*1.08f,-0.18f,axle*1.28f);
            wheel.transform.rotation = Quaternion.Euler(0,0,90);
            wheel.transform.localScale = new Vector3(0.72f,0.22f,0.72f);
            wheel.GetComponent<Renderer>().material = NewMaterial(new Color(0.055f,0.06f,0.065f));
        }
        MakeCube(name + " Front Lights", position + new Vector3(0,0.08f,2.02f),
            new Vector3(1.25f,0.18f,0.06f), new Color(0.92f,0.88f,0.65f));
    }

    static void MakeMountain(string name, Vector3 position, float scale)
    {
        var root = new GameObject(name);
        root.transform.position = position;
        Color rock = new Color(0.30f,0.32f,0.31f);
        Color rockLight = new Color(0.40f,0.41f,0.39f);
        // Broad overlapping rock masses create a readable mountain silhouette.
        MakeMountainRock(root.transform, name+" Lower Slope", new Vector3(0,5f,0), new Vector3(38f,12f,31f), rock, scale);
        MakeMountainRock(root.transform, name+" Middle Slope", new Vector3(1f,13f,0), new Vector3(27f,17f,23f), rockLight, scale);
        MakeMountainRock(root.transform, name+" Upper Peak", new Vector3(-1f,23f,1f), new Vector3(17f,22f,15f), rock, scale);
        MakeMountainRock(root.transform, name+" Snow Cap", new Vector3(-1.5f,35f,1.5f), new Vector3(8f,8f,7f), new Color(0.83f,0.87f,0.88f), scale);
        MakeMountainRock(root.transform, name+" Ridge A", new Vector3(-13f,15f,-2f), new Vector3(14f,14f,15f), rock, scale);
        MakeMountainRock(root.transform, name+" Ridge B", new Vector3(13f,12f,3f), new Vector3(17f,12f,18f), rockLight, scale);
    }

    static void MakeMountainRock(Transform parent, string name, Vector3 localPosition, Vector3 scale, Color color, float factor)
    {
        var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        rock.name = name;
        rock.transform.SetParent(parent,false);
        rock.transform.localPosition = localPosition * factor;
        rock.transform.localScale = scale * factor;
        rock.GetComponent<Renderer>().material = NewMaterial(color);
    }

    static void MakeTree(string name, Vector3 position, float scale)
    {
        var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = name + " Trunk";
        trunk.transform.position = position + Vector3.up * (1.7f * scale);
        trunk.transform.localScale = new Vector3(0.42f, 1.7f, 0.42f) * scale;
        trunk.GetComponent<Renderer>().material = NewMaterial(new Color(0.28f, 0.17f, 0.09f));

        var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        crown.name = name + " Leaves";
        crown.transform.position = position + Vector3.up * (3.7f * scale);
        crown.transform.localScale = new Vector3(2.7f, 2.5f, 2.7f) * scale;
        crown.GetComponent<Renderer>().material = NewMaterial(new Color(0.12f, 0.34f, 0.15f));

        var crown2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        crown2.name = name + " Upper Leaves";
        crown2.transform.position = position + Vector3.up * (4.7f * scale);
        crown2.transform.localScale = new Vector3(1.8f, 1.8f, 1.8f) * scale;
        crown2.GetComponent<Renderer>().material = NewMaterial(new Color(0.17f, 0.40f, 0.18f));
    }

    static GameObject MakeCube(string name, Vector3 position, Vector3 scale, Color color)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().material = NewMaterial(color);
        if (name.Contains("Water") || name.Contains("Sea"))
            obj.AddComponent<WaterSurfaceAnimator>();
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
