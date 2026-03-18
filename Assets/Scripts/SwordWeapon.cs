using System.Collections.Generic;
using UnityEngine;

public class SwordWeapon : MonoBehaviour
{
    public bool unlocked = false;
    public int level = 0;

    [Header("Attack Settings")]
    public float interval = 1.2f;
    public float range = 3.5f;
    public int damage = 3;
    public int hitCount = 2;

    [Header("Visual")]
    public float slashOffset = 0.9f;
    public float slashSize = 1.2f;
    public float slashDuration = 0.15f;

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
            Slash();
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
        hitCount += 1;
        interval = Mathf.Max(0.35f, interval - 0.08f);
        slashSize += 0.04f;

        Debug.Log("[SwordWeapon] 칼 무기 레벨: " + level);
    }

    void Slash()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        List<GameObject> validTargets = new List<GameObject>();

        float finalRange = range;
        if (stats != null)
        {
            finalRange = range * stats.GetRangeMultiplier();
        }

        foreach (GameObject e in enemies)
        {
            if (e == null) continue;

            float d = Vector2.Distance(transform.position, e.transform.position);
            if (d <= finalRange)
            {
                validTargets.Add(e);
            }
        }

        validTargets.Sort((a, b) =>
        {
            float da = Vector2.Distance(transform.position, a.transform.position);
            float db = Vector2.Distance(transform.position, b.transform.position);
            return da.CompareTo(db);
        });

        if (validTargets.Count == 0) return;

        Vector3 effectDir = (validTargets[0].transform.position - transform.position).normalized;
        ShowSlashEffect(effectDir);

        int count = Mathf.Min(hitCount, validTargets.Count);

        for (int i = 0; i < count; i++)
        {
            Health h = validTargets[i].GetComponent<Health>();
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

    void ShowSlashEffect(Vector3 dir)
    {
        Vector3 spawnPos = transform.position + dir * slashOffset;

        float finalSize = slashSize;
        if (stats != null)
        {
            finalSize = slashSize * stats.GetRangeMultiplier();
        }

        MeleeEffectVisual.CreateSlashEffect(spawnPos, dir, finalSize, slashDuration);
    }

    GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearest = null;
        float best = Mathf.Infinity;

        foreach (GameObject e in enemies)
        {
            if (e == null) continue;

            float d = Vector2.Distance(transform.position, e.transform.position);
            if (d < best)
            {
                best = d;
                nearest = e;
            }
        }

        return nearest;
    }
}