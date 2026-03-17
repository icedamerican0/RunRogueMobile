using System.Collections.Generic;
using UnityEngine;

public class LightningWeapon : MonoBehaviour
{
    public bool unlocked = false;
    public int level = 0;

    public float strikeInterval = 2.0f;
    public int damage = 3;
    public int chainCount = 2;
    public float chainRange = 3.5f;

    private float timer;

    void Update()
    {
        if (!unlocked) return;

        timer += Time.deltaTime;
        if (timer >= strikeInterval)
        {
            timer = 0f;
            Strike();
        }
    }

    public void UnlockOrUpgrade()
    {
        unlocked = true;
        level++;

        damage += 1;
        chainCount += 1;
        strikeInterval = Mathf.Max(0.5f, strikeInterval - 0.12f);

        Debug.Log("번개 무기 레벨: " + level);
    }

    void Strike()
    {
        GameObject startTarget = FindNearestEnemy();
        if (startTarget == null) return;

        List<GameObject> hitTargets = new List<GameObject>();
        GameObject current = startTarget;

        for (int i = 0; i < chainCount; i++)
        {
            if (current == null) break;
            if (hitTargets.Contains(current)) break;

            hitTargets.Add(current);

            Health h = current.GetComponent<Health>();
            if (h != null)
                h.TakeDamage(damage);

            current = FindNearestEnemyFrom(current.transform.position, hitTargets);
        }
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

    GameObject FindNearestEnemyFrom(Vector3 origin, List<GameObject> excluded)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearest = null;
        float best = Mathf.Infinity;

        foreach (GameObject e in enemies)
        {
            if (e == null) continue;
            if (excluded.Contains(e)) continue;

            float d = Vector2.Distance(origin, e.transform.position);
            if (d < best && d <= chainRange)
            {
                best = d;
                nearest = e;
            }
        }

        return nearest;
    }
}