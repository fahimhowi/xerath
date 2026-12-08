using UnityEngine;

public class WantedSystem : MonoBehaviour
{
    public Transform player;
    public int maxLevel = 5;
    public float decayDelay = 35f;
    public float decayInterval = 22f;
    public int Level { get; private set; }
    float lastIncident;
    float nextDecay;
    GameObject policeUnit;
    GameObject helicopterUnit;
    GameObject armyUnit;

    public void AddWanted(int amount = 1)
    {
        Level = Mathf.Clamp(Level + amount, 0, maxLevel);
        lastIncident = Time.time;
        nextDecay = lastIncident + decayDelay;
        RefreshResponse();
    }

    public void ClearWanted()
    {
        Level = 0;
        Destroy(policeUnit); Destroy(helicopterUnit); Destroy(armyUnit);
        policeUnit = null; helicopterUnit = null; armyUnit = null;
    }

    void Update()
    {
        if (Level > 0 && Time.time >= nextDecay && Time.time - lastIncident >= decayDelay)
        {
            Level--;
            nextDecay = Time.time + decayInterval;
            RefreshResponse();
        }
    }

    void RefreshResponse()
    {
        if (!player) return;
        if (Level >= 2 && !policeUnit)
            policeUnit = MakeResponse("POLICE RESPONSE", new Color(0.12f,0.22f,0.72f), player.position + new Vector3(18,0,18), 5.5f);
        if (Level < 2 && policeUnit) { Destroy(policeUnit); policeUnit = null; }
        if (Level >= 4 && !helicopterUnit)
            helicopterUnit = MakeResponse("POLICE HELICOPTER", new Color(0.16f,0.22f,0.30f), player.position + new Vector3(0,18,-22), 3.5f);
        if (Level < 4 && helicopterUnit) { Destroy(helicopterUnit); helicopterUnit = null; }
        if (Level >= 5 && !armyUnit)
            armyUnit = MakeResponse("ARMY SUPPORT (STORY EVENT)", new Color(0.28f,0.34f,0.24f), player.position + new Vector3(-22,0,-18), 4.2f);
        if (Level < 5 && armyUnit) { Destroy(armyUnit); armyUnit = null; }
    }

    GameObject MakeResponse(string title, Color color, Vector3 position, float speed)
    {
        GameObject unit = GameObject.CreatePrimitive(PrimitiveType.Cube);
        unit.name = title;
        unit.transform.position = position;
        unit.transform.localScale = title.Contains("HELICOPTER") ? new Vector3(2.4f,0.7f,3.4f) : new Vector3(2f,1f,3.8f);
        Shader shader = Shader.Find("Standard");
        if (!shader) shader = Shader.Find("Universal Render Pipeline/Lit");
        unit.GetComponent<Renderer>().material = new Material(shader) { color = color };
        ResponseUnit mover = unit.AddComponent<ResponseUnit>();
        mover.target = player; mover.speed = speed; mover.hover = title.Contains("HELICOPTER");
        return unit;
    }

    void OnGUI()
    {
        GUIStyle s = new GUIStyle(GUI.skin.label) { fontSize = 17, fontStyle = FontStyle.Bold };
        GUI.Label(new Rect(12, 128, 280, 28), "WANTED: " + new string('★', Level) + new string('☆', maxLevel-Level), s);
        if (GUI.Button(new Rect(Screen.width-142, 12, 130, 42), "CLEAR HEAT") && Level > 0)
            ClearWanted();
        if (GUI.Button(new Rect(Screen.width-142, 60, 130, 42), "CITY MISCHIEF +1"))
            AddWanted(1);
    }
}
