using UnityEngine;

public class PoisonWeapon : MonoBehaviour
{
    public bool unlocked = false;
    public int level = 0;

    public float interval = 1.6f;
    public float range = 9f;
    public int hitDamage = 1;
    public int tickDamage = 1;
    public float tickInterval = 0.5f;
    public float poisonDuration = 3f;

    private float timer;

    void Update()
    {
        if (!unlocked) return;

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            CastPoison();
        }
    }

    public void UnlockOrUpgrade()
    {
        unlocked = true;
        level++;

        hitDamage += 1;
        tickDamage += 1;
        poisonDuration += 0.5f;
        interval = Mathf.Max(0.5f, interval - 0.08f);

        Debug.Log("독 무기 레벨: " + level);
    }

    void CastPoison()
    {
        GameObject target = FindNearestEnemy();
        if (target == null) return;

        Health h = target.GetComponent<Health>();
        if (h != null)
            h.TakeDamage(hitDamage);

        PoisonEffect poison = target.GetComponent<PoisonEffect>();
        if (poison == null)
            poison = target.AddComponent<PoisonEffect>();

        poison.ApplyPoison(tickDamage, tickInterval, poisonDuration);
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