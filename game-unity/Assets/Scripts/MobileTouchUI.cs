using UnityEngine;

public class MobileTouchUI : MonoBehaviour
{
    public HeroMotor hero;
    public RopeGrapple rope;
    public Transform vehicle;
    public PrototypeVehicle vehicleDrive;
    public FollowCamera followCamera;
    public CombatSystem combat;
    public ArcadeAircraftController aircraftController;
    public BoatController[] boats;

    BoatController ActiveBoat
    {
        get
        {
            if (boats == null) return null;
            foreach (var boat in boats) if (boat && boat.IsBoarded) return boat;
            return null;
        }
    }
    public float vehicleUseDistance = 4f;
    bool driving;
    int cameraFinger = -1;

    void Update()
    {
        HandleCameraTouch();
        if (!hero) return;
        Vector2 move = Vector2.zero;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) move.y += 1;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) move.y -= 1;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) move.x -= 1;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) move.x += 1;
        if (move != Vector2.zero)
        {
            if (ActiveBoat) ActiveBoat.SetInput(move);
            else if (driving && vehicleDrive) vehicleDrive.SetInput(move);
            else hero.SetMove(move);
        }
        else if (ActiveBoat) ActiveBoat.SetInput(Vector2.zero);
        else if (driving && vehicleDrive) vehicleDrive.SetInput(Vector2.zero);
        else hero.SetMove(Vector2.zero);
    }

    void HandleCameraTouch()
    {
        if (!followCamera) return;
        if (Input.touchCount == 0) { cameraFinger = -1; return; }
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (touch.phase == TouchPhase.Began && touch.position.x > Screen.width * 0.42f)
                cameraFinger = touch.fingerId;
            if (touch.fingerId == cameraFinger && touch.phase == TouchPhase.Moved)
                followCamera.RotateCamera(touch.deltaPosition);
        }
    }

    void OnGUI()
    {
        float s = Mathf.Clamp(Screen.width / 390f, 0.8f, 1.5f);
        float w = 64f * s, h = 54f * s, pad = 14f * s;
        float x = pad, y = Screen.height - (h * 2f) - pad;
        GUIStyle style = new GUIStyle(GUI.skin.button);
        style.fontSize = Mathf.RoundToInt(19 * s);
        style.fontStyle = FontStyle.Bold;

        Vector2 move = Vector2.zero;
        if (GUI.RepeatButton(new Rect(x + w, y, w, h), "▲", style)) move.y = 1;
        if (GUI.RepeatButton(new Rect(x + w, y + h + 5, w, h), "▼", style)) move.y = -1;
        if (GUI.RepeatButton(new Rect(x, y + h, w, h), "◀", style)) move.x = -1;
        if (GUI.RepeatButton(new Rect(x + 2*w, y + h, w, h), "▶", style)) move.x = 1;
        if (ActiveBoat) ActiveBoat.SetInput(move);
        else if (driving && vehicleDrive) vehicleDrive.SetInput(move);
        else if (hero) hero.SetMove(move);

        float rx = Screen.width - w - pad;
        if (driving && vehicleDrive) vehicleDrive.SetBrake(GUI.RepeatButton(new Rect(rx, y + h + 5, w, h), "BRAKE", style));
        if (!driving && GUI.Button(new Rect(rx, y + h, w, h), "JUMP", style) && hero) hero.Jump();
        if (!driving && GUI.Button(new Rect(rx - w - 8, y + h, w, h), "ROPE", style) && rope) rope.BeginGrapple();
        if (GUI.Button(new Rect(rx, y, w, h), "SAVE", style) && hero) OfflineSave.SavePlayer(hero.transform);
        if (!driving && GUI.Button(new Rect(rx - w - 8, y - h - 7, w, h), "HIT", style) && combat) combat.Attack();
        if (GUI.Button(new Rect(Screen.width * 0.5f - w, Screen.height - h - pad, 2*w, h), "FLY / EXIT", style) && aircraftController) aircraftController.TryBoardOrExit();
        bool anyBoatBoarded = ActiveBoat != null;
        if (boats != null && GUI.Button(new Rect(Screen.width * 0.5f - w, Screen.height - 2*h - pad - 8, 2*w, h), anyBoatBoarded ? "EXIT BOAT" : "BOARD BOAT", style))
        {
            if (anyBoatBoarded) ActiveBoat.TryBoardOrExit();
            else
            {
                BoatController nearestBoat = null;
                float nearestDistance = float.MaxValue;
                if (hero)
                    foreach (var candidate in boats)
                        if (candidate)
                        {
                            float distance = Vector3.Distance(hero.transform.position, candidate.transform.position);
                            if (distance < candidate.boardDistance && distance < nearestDistance)
                            { nearestBoat = candidate; nearestDistance = distance; }
                        }
                if (nearestBoat) nearestBoat.TryBoardOrExit();
            }
        }

        bool closeToVehicle = vehicle && hero && Vector3.Distance(vehicle.position, hero.transform.position) <= vehicleUseDistance;
        if (GUI.Button(new Rect(rx - w - 8, y, w, h), driving ? "EXIT" : "DRIVE", style) && (driving || closeToVehicle))
        {
            driving = !driving;
            if (vehicleDrive) { vehicleDrive.SetInput(Vector2.zero); vehicleDrive.SetBrake(false); }
            if (hero)
            {
                Collider playerCollider = hero.GetComponent<Collider>();
                if (playerCollider) playerCollider.enabled = !driving;
            }
            if (followCamera) followCamera.target = driving ? vehicle : hero.transform;
            if (!driving && hero && vehicle) hero.transform.position = vehicle.position + vehicle.right * 2.2f;
        }

        GUI.Label(new Rect(pad, pad, 240*s, 28*s), "XERATH  |  COINS: " + OfflineSave.Coins,
            new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(16*s), fontStyle = FontStyle.Bold });
        GUI.Label(new Rect(pad, pad + 28*s, 300*s, 24*s),
            driving ? "DRIVING • Touch arrows to steer" : "Explore • Rope • Jump • Save",
            new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(12*s) });
    }
}
