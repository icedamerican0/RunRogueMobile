using UnityEngine;

public class DamageOnContact : MonoBehaviour
{
    public int damage = 1;
    public float hitCooldown = 0.7f;

    private float lastHitTime = -999f;

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        if (Time.time - lastHitTime < hitCooldown) return;

        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
            lastHitTime = Time.time;
        }
    }
}