using UnityEngine;

public class FistWeapon : MonoBehaviour
{
    public bool unlocked = false;
    public int level = 0;

    [Header("Attack Settings")]
    public float interval = 1.8f;
    public float range = 2.2f;
    public int damage = 8;

    [Header("Visual")]
    public float visualOffset = 0.9f;
    public float visualSize = 0.8f;
    public float visualDuration = 0.12f;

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
            Punch();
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
        interval = Mathf.Max(0.45f, interval - 0.1f);
        visualSize += 0.03f;

        Debug.Log("[FistWeapon] 주먹 무기 레벨: " + level);
    }

    void Punch()
    {
        GameObject target = FindNearestEnemy();
        if (target == null) return;

        Vector3 dir = (target.transform.position - transform.position).normalized;

        float finalRange = range;
        if (stats != null)
        {
            finalRange = range * stats.GetRangeMultiplier();
        }

        float dist = Vector2.Distance(transform.position, target.transform.position);
        if (dist > finalRange) return;

        ShowPunchEffect(dir);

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
    }

    void ShowPunchEffect(Vector3 dir)
    {
        Vector3 spawnPos = transform.position + dir * visualOffset;

        float finalSize = visualSize;
        if (stats != null)
        {
            finalSize = visualSize * stats.GetRangeMultiplier();
        }

        MeleeEffectVisual.CreatePunchEffect(spawnPos, dir, finalSize, visualDuration);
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