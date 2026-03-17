using UnityEngine;

public class FireWeapon : MonoBehaviour
{
    public bool unlocked = false;
    public int level = 0;

    public float interval = 1.4f;
    public float range = 9f;
    public int damage = 2;
    public float blastRadius = 1.2f;

    private float timer;

    void Update()
    {
        if (!unlocked) return;

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            CastFire();
        }
    }

    public void UnlockOrUpgrade()
    {
        unlocked = true;
        level++;

        damage += 1;
        blastRadius += 0.15f;
        interval = Mathf.Max(0.4f, interval - 0.08f);

        Debug.Log("불 무기 레벨: " + level);
    }

    void CastFire()
    {
        GameObject target = FindNearestEnemy();
        if (target == null) return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(target.transform.position, blastRadius);

        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Enemy")) continue;

            Health h = hit.GetComponent<Health>();
            if (h != null)
                h.TakeDamage(damage);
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
            if (d < best && d <= range)
            {
                best = d;
                nearest = e;
            }
        }

        return nearest;
    }
}