using UnityEngine;

public class ToxicFrostWeapon : MonoBehaviour
{
    public bool unlocked = false;
    public int level = 0;

    [Header("Attack Settings")]
    public float interval = 1.15f;
    public float range = 10f;

    [Header("AOE")]
    public int damage = 5;
    public float impactRadius = 2.2f;

    [Header("Ice Effect")]
    public float slowMultiplier = 0.5f;
    public float slowDuration = 2.4f;

    [Header("Poison Effect")]
    public int poisonTickDamage = 2;
    public float poisonTickInterval = 0.5f;
    public float poisonDuration = 2.8f;

    [Header("Visual")]
    public float projectileOffset = 0.35f;
    public float projectileSize = 0.5f;
    public float projectileDuration = 0.18f;
    public float iceImpactSize = 0.8f;
    public float poisonImpactSize = 0.82f;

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
            CastToxicFrost();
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
        impactRadius += 0.15f;
        slowDuration += 0.15f;
        poisonTickDamage += 1;
        poisonDuration += 0.25f;
        interval = Mathf.Max(0.35f, interval - 0.06f);
        projectileSize += 0.02f;

        Debug.Log("[ToxicFrostWeapon] Toxic Frost 레벨: " + level);
    }

    void CastToxicFrost()
    {
        GameObject target = FindNearestEnemy();
        if (target == null) return;

        Vector3 targetPos = target.transform.position;

        ShowProjectile(targetPos);
        ShowImpact(targetPos);

        float finalRadius = impactRadius;
        if (stats != null)
        {
            finalRadius = impactRadius * stats.GetRangeMultiplier();
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(targetPos, finalRadius);

        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Enemy")) continue;

            Health health = hit.GetComponent<Health>();
            if (health != null)
            {
                int finalDamage = damage;
                bool isCritical = false;

                if (stats != null)
                {
                    finalDamage = stats.GetCombatDamage(damage, out isCritical, true);
                }

                health.TakeDamage(finalDamage, isCritical);
            }

            IceEffect ice = hit.GetComponent<IceEffect>();
            if (ice == null)
            {
                ice = hit.gameObject.AddComponent<IceEffect>();
            }
            ice.ApplyIce(slowMultiplier, slowDuration);

            PoisonEffect poison = hit.GetComponent<PoisonEffect>();
            if (poison == null)
            {
                poison = hit.gameObject.AddComponent<PoisonEffect>();
            }

            int finalTickDamage = poisonTickDamage;
            if (stats != null)
            {
                finalTickDamage = Mathf.Max(1, Mathf.RoundToInt(poisonTickDamage * stats.GetDamageMultiplier()));
            }

            poison.ApplyPoison(finalTickDamage, poisonTickInterval, poisonDuration);
        }
    }

    void ShowProjectile(Vector3 targetPos)
    {
        Vector3 dir = (targetPos - transform.position).normalized;
        Vector3 spawnPos = transform.position + dir * projectileOffset;

        float finalSize = projectileSize;
        if (stats != null)
        {
            finalSize = projectileSize * stats.GetRangeMultiplier();
        }

        MagicProjectileVisual.CreateIceProjectile(
            spawnPos,
            targetPos,
            finalSize,
            projectileDuration
        );

        MagicProjectileVisual.CreatePoisonProjectile(
            spawnPos,
            targetPos,
            finalSize * 0.95f,
            projectileDuration
        );
    }

    void ShowImpact(Vector3 targetPos)
    {
        float finalIceSize = iceImpactSize;
        float finalPoisonSize = poisonImpactSize;

        if (stats != null)
        {
            float mult = stats.GetRangeMultiplier();
            finalIceSize *= mult;
            finalPoisonSize *= mult;
        }

        ImpactEffectVisual.CreateIceImpact(targetPos, finalIceSize, 0.17f);
        ImpactEffectVisual.CreatePoisonImpact(targetPos, finalPoisonSize, 0.19f);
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