using UnityEngine;

public class CombatSystem : MonoBehaviour
{
    public Transform player;
    public float range = 2.2f;
    public float damage = 35f;
    public float cooldown = 0.65f;
    public float health = 100f;
    float nextAttack;
    float nextRecovery;

    public void Attack()
    {
        if (!player || Time.time < nextAttack || health <= 0f) return;
        nextAttack = Time.time + cooldown;
        Vector3 center = player.position + player.forward * (range * 0.65f) + Vector3.up * 0.8f;
        Collider[] hits = Physics.OverlapSphere(center, range * 0.55f);
        foreach (Collider hit in hits)
        {
            CombatTarget target = hit.GetComponentInParent<CombatTarget>();
            if (target) target.ReceivePracticeHit(damage);
        }
    }

    public void Recover()
    {
        if (health < 100f && Time.time >= nextRecovery)
        {
            health = Mathf.Min(100f, health + 20f);
            nextRecovery = Time.time + 2f;
        }
    }

    void Update()
    {
        if (health < 100f && Time.time >= nextRecovery) Recover();
    }

    void OnGUI()
    {
        GUIStyle s = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold };
        GUI.Label(new Rect(12, 248, 220, 24), "PLAYER HEALTH: " + Mathf.RoundToInt(health), s);
    }
}