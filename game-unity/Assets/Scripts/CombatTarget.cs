using UnityEngine;

public class CombatTarget : MonoBehaviour
{
    public float health = 100f;
    public float respawnDelay = 5f;
    Renderer targetRenderer;
    Color originalColor;
    float respawnAt = -1f;
    bool disabledTarget;

    void Awake()
    {
        targetRenderer = GetComponent<Renderer>();
        if (targetRenderer) originalColor = targetRenderer.material.color;
    }

    public void ReceivePracticeHit(float amount)
    {
        if (disabledTarget) return;
        health = Mathf.Max(0f, health - amount);
        if (health <= 0f)
        {
            disabledTarget = true;
            respawnAt = Time.time + respawnDelay;
            if (targetRenderer) targetRenderer.material.color = Color.gray;
        }
        else if (targetRenderer) targetRenderer.material.color = new Color(1f, 0.55f, 0.2f);
    }

    void Update()
    {
        if (disabledTarget && Time.time >= respawnAt)
        {
            health = 100f;
            disabledTarget = false;
            if (targetRenderer) targetRenderer.material.color = originalColor;
        }
        else if (!disabledTarget && targetRenderer && health >= 100f)
            targetRenderer.material.color = originalColor;
    }
}