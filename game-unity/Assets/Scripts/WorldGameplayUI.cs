using UnityEngine;

public class WorldGameplayUI : MonoBehaviour
{
    public Transform player;
    public float interactionRange = 4.5f;
    WorldActionTarget nearest;
    PrototypeNPC nearestNPC;
    bool showDialogue;\n    bool showFullMap;

    void Update()
    {
        nearest = null;
        nearestNPC = null;
        float best = interactionRange;
        foreach (var target in FindObjectsOfType<WorldActionTarget>())
        {
            float d = Vector3.Distance(player.position, target.transform.position);
            if (d < best) { best = d; nearest = target; nearestNPC = null; }
        }
        foreach (var npc in FindObjectsOfType<PrototypeNPC>())
        {
            float d = Vector3.Distance(player.position, npc.transform.position);
            if (d < best) { best = d; nearestNPC = npc; nearest = null; }
        }
    }

    void DrawMiniMap()
    {
        float size = Mathf.Clamp(Screen.width * 0.30f, 112f, 148f);
        Rect map = showFullMap\n            ? new Rect(Screen.width * 0.08f, Screen.height * 0.12f, Screen.width * 0.84f, Screen.height * 0.70f)\n            : new Rect(Screen.width - size - 12f, 112f, size, size);
        GUI.Box(map, showFullMap ? "XERATH WORLD MAP  •  TAP MAP BUTTON TO CLOSE" : "XERATH MAP");
        Color old = GUI.color;
        GUI.color = new Color(0.25f,0.28f,0.30f,0.9f);
        GUI.DrawTexture(new Rect(map.x+8,map.y+size*0.48f,size-16,3), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(map.x+size*0.48f,map.y+20,3,size-28), Texture2D.whiteTexture);
        GUI.color = Color.yellow;
        DrawMapDot(map, new Vector3(72,0,-76), showFullMap ? 12f : 7f);
        GUI.color = Color.cyan;
        DrawMapDot(map, new Vector3(0,0,24), showFullMap ? 10f : 6f);
        GUI.color = Color.green;
        DrawMapDot(map, new Vector3(-45,0,35), showFullMap ? 10f : 6f);
        GUI.color = Color.red;
        if (player) DrawMapDot(map, player.position, showFullMap ? 13f : 7f);
        GUI.color = old;
    }

    void DrawMapDot(Rect map, Vector3 world, float diameter)
    {
        float usable = map.width - 18f;
        float px = map.x + 9f + (world.x + 130f) / 260f * usable;
        float py = map.y + 20f + (130f - world.z) / 260f * (map.height - 29f);
        GUI.DrawTexture(new Rect(px-diameter/2f,py-diameter/2f,diameter,diameter), Texture2D.whiteTexture);
    }

    void OnGUI()
    {
        float scale = Mathf.Clamp(Screen.width / 390f, 0.8f, 1.5f);
        GUIStyle style = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(16 * scale), fontStyle = FontStyle.Bold };
        GUIStyle label = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(15 * scale), fontStyle = FontStyle.Bold };
        float x = Screen.width - 150 * scale;
        float y = Screen.height - 190 * scale;

        bool active = PlayerPrefs.GetInt("xerath_mission_active", 0) == 1;
        bool done = PlayerPrefs.GetInt("xerath_mission_done", 0) == 1;
        string objective = active ? (PlayerPrefs.GetInt("xerath_guide_met", 0) == 1 ? "Mission: Reach the green marker" : "Mission: Talk to Rafi the city guide") : (done ? "Mission complete! +100 coins" : "Mission: Find the golden marker");
        GUI.Label(new Rect(12, 70 * scale, Screen.width - 24, 30 * scale), objective, label);
        GUI.Label(new Rect(12, 98 * scale, Screen.width - 24, 26 * scale), "DISTRICT: " + DistrictZone.CurrentDistrict, label);
        if (GUI.Button(new Rect(Screen.width - 142, 106, 130, 36), showFullMap ? "CLOSE MAP" : "FULL MAP"))\n            showFullMap = !showFullMap;\n        if (showFullMap) DrawMiniMap(); else DrawMiniMap();

        if (nearest && GUI.Button(new Rect(x, y, 138 * scale, 52 * scale), nearest.displayName, style))
        {
            nearest.Activate(player);
            showDialogue = false;
        }
        if (nearestNPC && GUI.Button(new Rect(x, y, 138 * scale, 52 * scale), "TALK", style))
        {
            showDialogue = true;
            if (PlayerPrefs.GetInt("xerath_mission_active", 0) == 1)
            {
                PlayerPrefs.SetInt("xerath_guide_met", 1);
                PlayerPrefs.Save();
            }
        }
        if (showDialogue && nearestNPC)
        {
            GUI.Box(new Rect(12, Screen.height - 120 * scale, Screen.width - 24, 95 * scale), nearestNPC.characterName + ": " + nearestNPC.CurrentLine);
            if (GUI.Button(new Rect(Screen.width - 112 * scale, Screen.height - 58 * scale, 90 * scale, 36 * scale), "NEXT", style))
                nearestNPC.NextLine();
        }
        else showDialogue = false;
    }
}
