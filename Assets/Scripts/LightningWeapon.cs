using System.Collections.Generic;
using UnityEngine;

public class LightningWeapon : MonoBehaviour
{
    public bool unlocked = false;
    public int level = 0;

    [Header("Attack Settings")]
    public float strikeInterval = 2.0f;
    public int damage = 3;

    [Header("Chain Settings")]
    public int chainCount = 3;
    public float chainRange = 3.5f;

    [Header("Visual Effect")]
    public float boltWidth = 0.12f;
    public float boltDuration = 0.12f;
    public int boltSegments = 6;
    public float boltRandomness = 0.18f;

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

        float finalInterval = strikeInterval;

        if (stats != null)
        {
            finalInterval = strikeInterval / stats.GetAttackSpeedMultiplier();
        }

        timer += Time.deltaTime;

        if (timer >= finalInterval)
        {
            timer = 0f;
            Strike();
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
        chainCount += 1;
        chainRange += 0.2f;
        strikeInterval = Mathf.Max(0.45f, strikeInterval - 0.12f);

        Debug.Log("[LightningWeapon] 번개 무기 레벨: " + level);
    }

    void Strike()
    {
        GameObject firstTarget = FindNearestEnemy();
        if (firstTarget == null) return;

        List<GameObject> hitTargets = new List<GameObject>();
        GameObject currentTarget = firstTarget;

        Vector3 previousPoint = transform.position;

        for (int i = 0; i < chainCount; i++)
        {
            if (currentTarget == null) break;
            if (hitTargets.Contains(currentTarget)) break;

            hitTargets.Add(currentTarget);

            CreateLightningEffect(previousPoint, currentTarget.transform.position);

            Health health = currentTarget.GetComponent<Health>();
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

            previousPoint = currentTarget.transform.position;
            currentTarget = FindNearestEnemyFrom(previousPoint, hitTargets);
        }
    }

    void CreateLightningEffect(Vector3 start, Vector3 end)
    {
        LightningBoltEffect.CreateBolt(start, end, boltWidth, boltDuration, boltSegments, boltRandomness);
    }

    GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearest = null;
        float bestDistance = Mathf.Infinity;

        float maxSearchRange = chainRange * 2f;
        if (stats != null)
        {
            maxSearchRange *= stats.GetRangeMultiplier();
        }

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null) continue;

            float dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist < bestDistance && dist <= maxSearchRange)
            {
                bestDistance = dist;
                nearest = enemy;
            }
        }

        return nearest;
    }

    GameObject FindNearestEnemyFrom(Vector3 origin, List<GameObject> excluded)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearest = null;
        float bestDistance = Mathf.Infinity;

        float finalChainRange = chainRange;
        if (stats != null)
        {
            finalChainRange = chainRange * stats.GetRangeMultiplier();
        }

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null) continue;
            if (excluded.Contains(enemy)) continue;

            float dist = Vector2.Distance(origin, enemy.transform.position);
            if (dist < bestDistance && dist <= finalChainRange)
            {
                bestDistance = dist;
                nearest = enemy;
            }
        }

        return nearest;
    }
}