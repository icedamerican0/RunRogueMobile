using UnityEngine;

public class FireWeapon : MonoBehaviour
{
    public bool unlocked = false;
    public int level = 0;

    [Header("Attack Settings")]
    public float interval = 1.4f;
    public float range = 9f;

    [Header("Explosion")]
    public int damage = 3;
    public float explosionRadius = 1.5f;

    [Header("Visual Projectile")]
    public float projectileOffset = 0.35f;
    public float projectileSize = 0.45f;
    public float projectileDuration = 0.16f;

    [Header("Impact Visual")]
    public float impactSize = 0.7f;
    public float impactDuration = 0.16f;

    private float timer;
    private PlayerStats stats;
    private const int MAX_LEVEL = 7;

    void Awake()
    {
        stats = GetComponent<PlayerStats>();
    }

    void Update()
    {
        if (!unlocked) return;

        float finalInterval = interval;

        if (stats != null)
        {
            finalInterval = interval / stats.GetAttackSpeedMultiplier();
        }

        timer += Time.deltaTime;

        if (timer >= finalInterval)
        {
            timer = 0f;
            CastFire();
        }
    }

    public void UnlockOrUpgrade()
    {
        if (level >= MAX_LEVEL)
        {
            level = MAX_LEVEL;
            return;
        }

        unlocked = true;
        level++;

        damage += 2;
        explosionRadius += 0.2f;
        interval = Mathf.Max(0.4f, interval - 0.08f);
        projectileSize += 0.02f;
        impactSize += 0.03f;

        Debug.Log("[FireWeapon] 레벨: " + level);
    }

    void CastFire()
    {
        GameObject target = FindNearestEnemy();
        if (target == null) return;

        Vector3 targetPos = target.transform.position;
        ShowFireProjectile(targetPos);
        ShowFireImpact(targetPos);

        float finalRadius = explosionRadius;

        if (stats != null)
        {
            finalRadius = explosionRadius * stats.GetRangeMultiplier();
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(targetPos, finalRadius);

        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Enemy")) continue;

            Health h = hit.GetComponent<Health>();
            if (h != null)
            {
                int finalDamage = damage;
                bool isCritical = false;

                if (stats != null)
                {
                    finalDamage = stats.GetCombatDamage(damage, out isCritical, true);
                }

                h.TakeDamage(finalDamage, isCritical);
            }
        }
    }

    void ShowFireProjectile(Vector3 targetPos)
    {
        Vector3 dir = (targetPos - transform.position).normalized;
        Vector3 spawnPos = transform.position + dir * projectileOffset;

        float finalSize = projectileSize;
        if (stats != null)
        {
            finalSize = projectileSize * stats.GetRangeMultiplier();
        }

        MagicProjectileVisual.CreateFireProjectile(spawnPos, targetPos, finalSize, projectileDuration);
    }

    void ShowFireImpact(Vector3 targetPos)
    {
        float finalSize = impactSize;
        if (stats != null)
        {
            finalSize = impactSize * stats.GetRangeMultiplier();
        }

        ImpactEffectVisual.CreateFireImpact(targetPos, finalSize, impactDuration);
    }

    GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearest = null;
        float best = Mathf.Infinity;

        float finalRange = range;

        if (stats != null)
        {
            finalRange = range * stats.GetRangeMultiplier();
        }

        foreach (GameObject e in enemies)
        {
            if (e == null) continue;
            float d = Vector2.Distance(transform.position, e.transform.position);
            if (d < best && d <= finalRange)
            {
                best = d;
                nearest = e;
            }
        }

        return nearest;
    }
}