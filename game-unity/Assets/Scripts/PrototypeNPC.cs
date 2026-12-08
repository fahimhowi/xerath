using UnityEngine;

public class PrototypeNPC : MonoBehaviour
{
    public string characterName = "Rafi";
    [TextArea] public string[] dialogue = {
        "Welcome to Xerath City.",
        "The city is still growing. Explore the streets and find the golden marker.",
        "You can visit the shop and the small house nearby."
    };
    int line;

    public string CurrentLine
    {
        get
        {
            if (dialogue == null || dialogue.Length == 0) return "Hello, traveller.";
            return dialogue[Mathf.Clamp(line, 0, dialogue.Length - 1)];
        }
    }

    public void NextLine()
    {
        if (dialogue != null && dialogue.Length > 0)
            line = (line + 1) % dialogue.Length;
    }

    public void ResetDialogue() { line = 0; }

    void Update()
    {
        transform.Rotate(0f, 12f * Time.deltaTime, 0f, Space.World);
    }
}
