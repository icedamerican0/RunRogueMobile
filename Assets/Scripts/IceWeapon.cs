using UnityEngine;

public class IceWeapon : MonoBehaviour
{
    public bool unlocked = false;
    public int level = 0;

    [Header("Attack Settings")]
    public float interval = 1.5f;
    public float range = 9f;
    public int damage = 2;

    [Header("Ice Control")]
    public float slowMultiplier = 0.7f;
    public float slowDuration = 2f;

    [Header("Visual Projectile")]
    public float projectileOffset = 0.35f;
    public float projectileSize = 0.42f;
    public float projectileDuration = 0.18f;

    [Header("Impact Visual")]
    public float impactSize = 0.62f;
    public float impactDuration = 0.15f;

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
            CastIce();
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

        damage += 1;
        slowDuration += 0.3f;
        interval = Mathf.Max(0.5f, interval - 0.08f);
        projectileSize += 0.02f;
        impactSize += 0.02f;

        Debug.Log("[IceWeapon] 레벨: " + level);
    }

    void CastIce()
    {
        GameObject target = FindNearestEnemy();
        if (target == null) return;

        Vector3 targetPos = target.transform.position;
        ShowIceProjectile(targetPos);
        ShowIceImpact(targetPos);

        Health h = target.GetComponent<Health>();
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

        IceEffect ice = target.GetComponent<IceEffect>();
        if (ice == null)
        {
            ice = target.AddComponent<IceEffect>();
        }

        ice.ApplyIce(slowMultiplier, slowDuration);
    }

    void ShowIceProjectile(Vector3 targetPos)
    {
        Vector3 dir = (targetPos - transform.position).normalized;
        Vector3 spawnPos = transform.position + dir * projectileOffset;

        float finalSize = projectileSize;
        if (stats != null)
        {
            finalSize = projectileSize * stats.GetRangeMultiplier();
        }

        MagicProjectileVisual.CreateIceProjectile(spawnPos, targetPos, finalSize, projectileDuration);
    }

    void ShowIceImpact(Vector3 targetPos)
    {
        float finalSize = impactSize;
        if (stats != null)
        {
            finalSize = impactSize * stats.GetRangeMultiplier();
        }

        ImpactEffectVisual.CreateIceImpact(targetPos, finalSize, impactDuration);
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