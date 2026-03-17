using UnityEngine;

public class IceWeapon : MonoBehaviour
{
    public bool unlocked = false;
    public int level = 0;

    public float interval = 1.5f;
    public float range = 9f;
    public int damage = 1;
    public float slowMultiplier = 0.5f;
    public float slowDuration = 2f;

    private float timer;

    void Update()
    {
        if (!unlocked) return;

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            CastIce();
        }
    }

    public void UnlockOrUpgrade()
    {
        unlocked = true;
        level++;

        damage += 1;
        slowDuration += 0.3f;
        interval = Mathf.Max(0.5f, interval - 0.08f);

        Debug.Log("얼음 무기 레벨: " + level);
    }

    void CastIce()
    {
        GameObject target = FindNearestEnemy();
        if (target == null) return;

        Health h = target.GetComponent<Health>();
        if (h != null)
            h.TakeDamage(damage);

        SlowEffect slow = target.GetComponent<SlowEffect>();
        if (slow == null)
            slow = target.AddComponent<SlowEffect>();

        slow.ApplySlow(slowMultiplier, slowDuration);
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
            if (d < best && d <= range)
            {
                best = d;
                nearest = e;
            }
        }

        return nearest;
    }
}