using UnityEngine;

public class MobileTouchUI : MonoBehaviour
{
    public HeroMotor hero;
    public RopeGrapple rope;
    public Transform vehicle;
    public float vehicleUseDistance = 4f;

    void Update()
    {
        if (!hero) return;
        Vector2 move = Vector2.zero;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) move.y += 1;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) move.y -= 1;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) move.x -= 1;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) move.x += 1;
        if (move != Vector2.zero) hero.SetMove(move);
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
        if (hero) hero.SetMove(move);

        float rx = Screen.width - w - pad;
        if (GUI.Button(new Rect(rx, y + h, w, h), "JUMP", style) && hero) hero.Jump();
        if (GUI.Button(new Rect(rx - w - 8, y + h, w, h), "ROPE", style) && rope) rope.BeginGrapple();
        if (GUI.Button(new Rect(rx, y, w, h), "SAVE", style) && hero) OfflineSave.SavePlayer(hero.transform);
        if (GUI.Button(new Rect(rx - w - 8, y, w, h), "USE", style) && vehicle && hero &&
            Vector3.Distance(vehicle.position, hero.transform.position) <= vehicleUseDistance)
            Debug.Log("Vehicle interaction prototype: driving controls are next milestone.");

        GUI.Label(new Rect(pad, pad, 240*s, 28*s), "XERATH  |  COINS: " + OfflineSave.Coins,
            new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(16*s), fontStyle = FontStyle.Bold });
        GUI.Label(new Rect(pad, pad + 28*s, 300*s, 24*s), "Explore • Rope • Jump • Save",
            new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(12*s) });
    }
}
