using UnityEngine;

public class PoisonWeapon : MonoBehaviour
{
    public bool unlocked = false;
    public int level = 0;

    [Header("Attack Settings")]
    public float interval = 1.6f;
    public float range = 9f;

    [Header("Direct Hit")]
    public int hitDamage = 1;

    [Header("Poison DOT")]
    public int tickDamage = 1;
    public float tickInterval = 0.5f;
    public float poisonDuration = 3f;

    [Header("Visual Projectile")]
    public float projectileOffset = 0.35f;
    public float projectileSize = 0.44f;
    public float projectileDuration = 0.18f;

    [Header("Impact Visual")]
    public float impactSize = 0.65f;
    public float impactDuration = 0.18f;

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
            CastPoison();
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

        hitDamage += 1;
        tickDamage += 1;
        poisonDuration += 0.5f;
        interval = Mathf.Max(0.45f, interval - 0.08f);
        projectileSize += 0.02f;
        impactSize += 0.02f;

        Debug.Log("[PoisonWeapon] 독 무기 레벨: " + level);
    }

    void CastPoison()
    {
        GameObject target = FindNearestEnemy();
        if (target == null) return;

        Vector3 targetPos = target.transform.position;
        ShowPoisonProjectile(targetPos);
        ShowPoisonImpact(targetPos);

        Health health = target.GetComponent<Health>();
        if (health != null)
        {
            int finalHitDamage = hitDamage;
            bool isCritical = false;

            if (stats != null)
            {
                finalHitDamage = stats.GetCombatDamage(hitDamage, out isCritical, true);
            }

            health.TakeDamage(finalHitDamage, isCritical);
        }

        PoisonEffect poison = target.GetComponent<PoisonEffect>();
        if (poison == null)
        {
            poison = target.AddComponent<PoisonEffect>();
        }

        int finalTickDamage = tickDamage;
        float finalTickInterval = tickInterval;
        float finalDuration = poisonDuration;

        if (stats != null)
        {
            finalTickDamage = Mathf.Max(1, Mathf.RoundToInt(tickDamage * stats.GetDamageMultiplier()));
        }

        poison.ApplyPoison(finalTickDamage, finalTickInterval, finalDuration);
    }

    void ShowPoisonProjectile(Vector3 targetPos)
    {
        Vector3 dir = (targetPos - transform.position).normalized;
        Vector3 spawnPos = transform.position + dir * projectileOffset;

        float finalSize = projectileSize;
        if (stats != null)
        {
            finalSize = projectileSize * stats.GetRangeMultiplier();
        }

        MagicProjectileVisual.CreatePoisonProjectile(spawnPos, targetPos, finalSize, projectileDuration);
    }

    void ShowPoisonImpact(Vector3 targetPos)
    {
        float finalSize = impactSize;
        if (stats != null)
        {
            finalSize = impactSize * stats.GetRangeMultiplier();
        }

        ImpactEffectVisual.CreatePoisonImpact(targetPos, finalSize, impactDuration);
    }

    GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearest = null;
        float bestDistance = Mathf.Infinity;

        float finalRange = range;

        if (stats != null)
        {
            finalRange = range * stats.GetRangeMultiplier();
        }

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null) continue;

            float dist = Vector2.Distance(transform.position, enemy.transform.position);

            if (dist < bestDistance && dist <= finalRange)
            {
                bestDistance = dist;
                nearest = enemy;
            }
        }

        return nearest;
    }
}