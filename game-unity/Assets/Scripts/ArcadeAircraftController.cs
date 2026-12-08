using UnityEngine;

public class ArcadeAircraftController : MonoBehaviour
{
    public Transform player;
    public HeroMotor hero;
    public FollowCamera followCamera;
    public float boardDistance = 7f;

    Transform aircraft;
    AircraftPatrol patrol;
    bool flying;
    bool helicopter;
    float throttle;
    float turnInput;
    float liftInput;
    float speed;
    float verticalSpeed;

    public bool IsFlying => flying;

    public bool TryBoardOrExit()
    {
        if (flying) { ExitAircraft(); return true; }
        if (!player) return false;

        AircraftPatrol[] aircrafts = FindObjectsOfType<AircraftPatrol>();
        float best = boardDistance;
        AircraftPatrol chosen = null;
        foreach (var candidate in aircrafts)
        {
            float d = Vector3.Distance(player.position, candidate.transform.position);
            if (d < best) { best = d; chosen = candidate; }
        }
        if (!chosen) return false;

        aircraft = chosen.transform;
        patrol = chosen;
        helicopter = aircraft.name.ToLower().Contains("helicopter");
        patrol.enabled = false;
        flying = true;
        speed = helicopter ? 5f : 9f;
        verticalSpeed = 0f;
        if (hero) hero.SetMove(Vector2.zero);
        player.gameObject.SetActive(false);
        if (followCamera) followCamera.target = aircraft;
        return true;
    }

    void ExitAircraft()
    {
        if (!flying) return;
        if (player)
        {
            if (aircraft)
            {
                Vector3 side = aircraft.right * 3f;
                player.position = aircraft.position + side + Vector3.up * 1.2f;
            }
            player.gameObject.SetActive(true);
            if (followCamera) followCamera.target = player;
        }
        if (patrol) patrol.enabled = true;
        aircraft = null;
        patrol = null;
        flying = false;
        throttle = turnInput = liftInput = 0f;
    }

    void Update()
    {
        if (!flying || !aircraft) return;
        float acceleration = helicopter ? 12f : 8f;
        float maxSpeed = helicopter ? 24f : 48f;
        speed = Mathf.Clamp(speed + throttle * acceleration * Time.deltaTime, 0f, maxSpeed);
        aircraft.Rotate(Vector3.up, turnInput * (helicopter ? 65f : 42f) * Time.deltaTime, Space.World);

        if (helicopter)
        {
            verticalSpeed = Mathf.MoveTowards(verticalSpeed, liftInput * 10f, 8f * Time.deltaTime);
        }
        else
        {
            float desiredLift = speed > 15f ? 2.5f : 0f;
            verticalSpeed = Mathf.MoveTowards(verticalSpeed, desiredLift + liftInput * 5f, 2.8f * Time.deltaTime);
        }

        aircraft.position += aircraft.forward * speed * Time.deltaTime;
        aircraft.position += Vector3.up * verticalSpeed * Time.deltaTime;
        Vector3 p = aircraft.position;
        p.x = Mathf.Clamp(p.x, -122f, 122f);
        p.z = Mathf.Clamp(p.z, -122f, 122f);
        p.y = Mathf.Clamp(p.y, helicopter ? 2f : 1.5f, 75f);
        aircraft.position = p;
        aircraft.rotation = Quaternion.Euler(
            Mathf.Clamp(-liftInput * (helicopter ? 3f : 8f), -12f, 12f),
            aircraft.eulerAngles.y,
            Mathf.Clamp(-turnInput * 10f, -18f, 18f));
    }

    void OnGUI()
    {
        if (!flying) return;
        float s = Mathf.Clamp(Screen.width / 390f, 0.8f, 1.35f);
        float w = 66f*s, h = 54f*s, y = Screen.height - h - 22f;
        GUIStyle st = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(17*s), fontStyle = FontStyle.Bold };
        GUI.Label(new Rect(12, 54, 250, 26), helicopter ? "HELICOPTER • ARCADE FLIGHT" : "AIRPLANE • ARCADE FLIGHT",
            new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(14*s), fontStyle = FontStyle.Bold });
        if (GUI.RepeatButton(new Rect(12,y,w,h), "LEFT", st)) turnInput = -1;
        else if (GUI.RepeatButton(new Rect(20+w,y,w,h), "RIGHT", st)) turnInput = 1;
        else turnInput = 0;
        if (GUI.RepeatButton(new Rect(Screen.width-2*w-24,y,w,h), "UP", st)) liftInput = 1;
        else if (GUI.RepeatButton(new Rect(Screen.width-w-12,y,w,h), "DOWN", st)) liftInput = -1;
        else liftInput = 0;
        if (GUI.RepeatButton(new Rect(Screen.width/2f-w/2f,y,w,h), "GO", st)) throttle = 1;
        else throttle = -0.35f;
        if (GUI.Button(new Rect(Screen.width-118, 12, 106, 38), "EXIT", st)) ExitAircraft();
        GUI.Label(new Rect(12, 82, 220, 24), "Speed: " + Mathf.RoundToInt(speed) + " | Alt: " + Mathf.RoundToInt(aircraft.position.y), st);
    }
}