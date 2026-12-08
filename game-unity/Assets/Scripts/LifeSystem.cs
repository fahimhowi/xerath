using UnityEngine;

public class LifeSystem : MonoBehaviour
{
    public float energy = 100f;
    public float hunger = 100f;
    public float cash = 250f;
    void Update()
    {
        hunger = Mathf.Max(0, hunger - Time.deltaTime * 0.018f);
        energy = Mathf.Max(0, energy - Time.deltaTime * 0.012f);
    }
    void OnGUI()
    {
        GUIStyle s = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold };
        GUI.Label(new Rect(12, 158, 250, 24), "LIFE  Energy " + Mathf.RoundToInt(energy) + " | Food " + Mathf.RoundToInt(hunger), s);
        GUI.Label(new Rect(12, 182, 220, 24), "CASH  $" + Mathf.RoundToInt(cash), s);
        if (GUI.Button(new Rect(12, 210, 94, 38), "EAT $10") && cash >= 10)
        { cash -= 10; hunger = Mathf.Min(100, hunger + 35); }
        if (GUI.Button(new Rect(112, 210, 94, 38), "REST"))
        { energy = Mathf.Min(100, energy + 40); }
        if (GUI.Button(new Rect(212, 210, 94, 38), "JOB +$25"))
        { cash += 25; energy = Mathf.Max(0, energy - 8); }
    }
}
