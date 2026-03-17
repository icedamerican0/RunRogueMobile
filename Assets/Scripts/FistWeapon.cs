using UnityEngine;

public class FistWeapon : MonoBehaviour
{
    public bool unlocked = false;
    public int level = 0;

    public float interval = 1.8f;
    public float range = 2.2f;
    public int damage = 8;

    private float timer;

    void Update()
    {
        if (!unlocked) return;

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            Punch();
        }
    }

    public void UnlockOrUpgrade()
    {
        unlocked = true;
        level++;

        damage += 3;
        interval = Mathf.Max(0.45f, interval - 0.1f);

        Debug.Log("주먹 무기 레벨: " + level);
    }

    void Punch()
    {
        GameObject target = FindNearestEnemy();
        if (target == null) return;

        float dist = Vector2.Distance(transform.position, target.transform.position);
        if (dist > range) return;

        Health h = target.GetComponent<Health>();
        if (h != null)
            h.TakeDamage(damage);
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