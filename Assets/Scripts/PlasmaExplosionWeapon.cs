using System.Collections.Generic;
using UnityEngine;

public class PlasmaExplosionWeapon : MonoBehaviour
{
    public bool unlocked = false;
    public int level = 0;

    [Header("Attack")]
    public float interval = 1.0f;
    public float range = 10f;

    [Header("Explosion")]
    public int damage = 8;
    public float explosionRadius = 2.5f;

    [Header("Chain Lightning")]
    public int chainCount = 3;
    public float chainRange = 3.5f;

    [Header("Visual")]
    public float projectileOffset = 0.35f;
    public float projectileSize = 0.6f;
    public float projectileDuration = 0.18f;
    public float fireImpactSize = 1.0f;
    public float lightningImpactSize = 1.1f;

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
            Cast();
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

        damage += 3;
        explosionRadius += 0.2f;
        chainCount += 1;
        chainRange += 0.15f;
        interval = Mathf.Max(0.35f, interval - 0.05f);
        projectileSize += 0.02f;

        Debug.Log("[PlasmaExplosionWeapon] 레벨: " + level);
    }

    void Cast()
    {
        GameObject target = FindNearestEnemy();
        if (target == null) return;

        Vector3 targetPos = target.transform.position;

        ShowProjectile(targetPos);
        ShowImpact(targetPos);

        float finalRadius = explosionRadius;
        if (stats != null)
        {
            finalRadius *= stats.GetRangeMultiplier();
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(targetPos, finalRadius);
        List<GameObject> alreadyHit = new List<GameObject>();

        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Enemy")) continue;

            DealDamage(hit.gameObject);
            if (!alreadyHit.Contains(hit.gameObject))
            {
                alreadyHit.Add(hit.gameObject);
            }
        }

        ChainLightning(targetPos, alreadyHit);
    }

    void DealDamage(GameObject enemy)
    {
        Health h = enemy.GetComponent<Health>();
        if (h == null) return;

        int finalDamage = damage;
        bool isCritical = false;

        if (stats != null)
        {
            finalDamage = stats.GetCombatDamage(damage, out isCritical, true);
        }

        h.TakeDamage(finalDamage, isCritical);
    }

    void ChainLightning(Vector3 origin, List<GameObject> excluded)
    {
        Vector3 currentPoint = origin;

        float finalChainRange = chainRange;
        if (stats != null)
        {
            finalChainRange *= stats.GetRangeMultiplier();
        }

        for (int i = 0; i < chainCount; i++)
        {
            GameObject next = FindNearestFrom(currentPoint, excluded, finalChainRange);
            if (next == null) break;

            excluded.Add(next);

            DealDamage(next);

            LightningBoltEffect.CreateBolt(
                currentPoint,
                next.transform.position,
                0.12f,
                0.12f,
                6,
                0.2f
            );

            currentPoint = next.transform.position;
        }
    }

    void ShowProjectile(Vector3 targetPos)
    {
        Vector3 dir = (targetPos - transform.position).normalized;
        Vector3 spawnPos = transform.position + dir * projectileOffset;

        float finalSize = projectileSize;
        if (stats != null)
        {
            finalSize *= stats.GetRangeMultiplier();
        }

        MagicProjectileVisual.CreateFireProjectile(
            spawnPos,
            targetPos,
            finalSize,
            projectileDuration
        );
    }

    void ShowImpact(Vector3 targetPos)
    {
        float finalFireSize = fireImpactSize;
        float finalLightningSize = lightningImpactSize;

        if (stats != null)
        {
            float mult = stats.GetRangeMultiplier();
            finalFireSize *= mult;
            finalLightningSize *= mult;
        }

        ImpactEffectVisual.CreateFireImpact(targetPos, finalFireSize, 0.15f);
        ImpactEffectVisual.CreateLightningImpact(targetPos, finalLightningSize, 0.15f);
    }

    GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        GameObject nearest = null;
        float best = Mathf.Infinity;

        float finalRange = range;
        if (stats != null)
        {
            finalRange *= stats.GetRangeMultiplier();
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

    GameObject FindNearestFrom(Vector3 origin, List<GameObject> excluded, float maxRange)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        GameObject nearest = null;
        float best = Mathf.Infinity;

        foreach (GameObject e in enemies)
        {
            if (e == null) continue;
            if (excluded.Contains(e)) continue;

            float d = Vector2.Distance(origin, e.transform.position);
            if (d < best && d <= maxRange)
            {
                best = d;
                nearest = e;
            }
        }

        return nearest;
    }
}