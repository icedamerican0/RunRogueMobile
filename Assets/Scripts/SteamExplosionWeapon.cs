using UnityEngine;

public class SteamExplosionWeapon : MonoBehaviour
{
    public bool unlocked = false;
    public int level = 0;

    [Header("Attack Settings")]
    public float interval = 1.2f;
    public float range = 10f;

    [Header("Explosion")]
    public int damage = 6;
    public float explosionRadius = 2.4f;

    [Header("Control Effect")]
    public float slowMultiplier = 0.45f;
    public float slowDuration = 2.5f;

    [Header("Visual")]
    public float projectileOffset = 0.35f;
    public float projectileSize = 0.55f;
    public float projectileDuration = 0.18f;
    public float fireImpactSize = 0.9f;
    public float iceImpactSize = 0.85f;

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
            CastSteamExplosion();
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
        explosionRadius += 0.18f;
        slowDuration += 0.15f;
        interval = Mathf.Max(0.35f, interval - 0.06f);
        projectileSize += 0.02f;

        Debug.Log("[SteamExplosionWeapon] Steam Explosion 레벨: " + level);
    }

    void CastSteamExplosion()
    {
        GameObject target = FindNearestEnemy();
        if (target == null) return;

        Vector3 targetPos = target.transform.position;
        ShowSteamProjectile(targetPos);
        ShowSteamImpact(targetPos);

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

            IceEffect ice = hit.GetComponent<IceEffect>();
            if (ice == null)
            {
                ice = hit.gameObject.AddComponent<IceEffect>();
            }

            ice.ApplyIce(slowMultiplier, slowDuration);
        }
    }

    void ShowSteamProjectile(Vector3 targetPos)
    {
        Vector3 dir = (targetPos - transform.position).normalized;
        Vector3 spawnPos = transform.position + dir * projectileOffset;

        float finalSize = projectileSize;
        if (stats != null)
        {
            finalSize = projectileSize * stats.GetRangeMultiplier();
        }

        MagicProjectileVisual.CreateFireProjectile(spawnPos, targetPos, finalSize, projectileDuration);
        MagicProjectileVisual.CreateIceProjectile(spawnPos, targetPos, finalSize * 0.9f, projectileDuration);
    }

    void ShowSteamImpact(Vector3 targetPos)
    {
        float finalFireSize = fireImpactSize;
        float finalIceSize = iceImpactSize;

        if (stats != null)
        {
            float mult = stats.GetRangeMultiplier();
            finalFireSize *= mult;
            finalIceSize *= mult;
        }

        ImpactEffectVisual.CreateFireImpact(targetPos, finalFireSize, 0.16f);
        ImpactEffectVisual.CreateIceImpact(targetPos, finalIceSize, 0.18f);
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