using System.Collections.Generic;
using UnityEngine;

public class SwordWeapon : MonoBehaviour
{
    public bool unlocked = false;
    public int level = 0;

    public float interval = 1.2f;
    public float range = 3.5f;
    public int damage = 3;
    public int hitCount = 2;

    private float timer;

    void Update()
    {
        if (!unlocked) return;

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            Slash();
        }
    }

    public void UnlockOrUpgrade()
    {
        unlocked = true;
        level++;

        damage += 1;
        hitCount += 1;
        interval = Mathf.Max(0.35f, interval - 0.08f);

        Debug.Log("칼 무기 레벨: " + level);
    }

    void Slash()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        List<GameObject> valid = new List<GameObject>();

        foreach (GameObject e in enemies)
        {
            if (e == null) continue;

            float d = Vector2.Distance(transform.position, e.transform.position);
            if (d <= range)
                valid.Add(e);
        }

        valid.Sort((a, b) =>
        {
            float da = Vector2.Distance(transform.position, a.transform.position);
            float db = Vector2.Distance(transform.position, b.transform.position);
            return da.CompareTo(db);
        });

        int count = Mathf.Min(hitCount, valid.Count);

        for (int i = 0; i < count; i++)
        {
            Health h = valid[i].GetComponent<Health>();
            if (h != null)
                h.TakeDamage(damage);
        }
    }
}