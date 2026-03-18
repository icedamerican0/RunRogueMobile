using UnityEngine;

public class AutoShooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float shootInterval = 0.5f;
    public float shootRange = 25f;

    public int bulletCount = 1;
    public int maxBulletCount = 1;
    public float bulletSpeedBonus = 0f;
    public float spreadAngle = 15f;

    public bool starterGunEnabled = true;

    float timer;

    private float baseShootInterval;
    private float baseShootRange;
    private PlayerStats stats;

    void Awake()
    {
        baseShootInterval = shootInterval;
        baseShootRange = shootRange;
        stats = GetComponent<PlayerStats>();
    }

    void Update()
    {
        if (!starterGunEnabled) return;

        float finalInterval = baseShootInterval;
        if (stats != null)
        {
            finalInterval = baseShootInterval / stats.GetAttackSpeedMultiplier();
        }

        timer += Time.deltaTime;
        if (timer >= finalInterval)
        {
            timer = 0f;
            ShootAtNearestEnemy();
        }
    }

    public void DisableStarterGun()
    {
        starterGunEnabled = false;
        Debug.Log("기본 총 비활성화");
    }

    void ShootAtNearestEnemy()
    {
        if (bulletPrefab == null) return;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length == 0) return;

        float finalRange = baseShootRange;
        if (stats != null)
        {
            finalRange = baseShootRange * stats.GetRangeMultiplier();
        }

        GameObject nearest = null;
        float best = Mathf.Infinity;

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

        if (nearest == null) return;

        Vector2 dir = (nearest.transform.position - transform.position).normalized;
        FireOneBullet(dir);
    }

    void FireOneBullet(Vector2 dir)
    {
        Vector3 spawnPos = transform.position + (Vector3)dir * 0.6f;
        GameObject b = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);

        Bullet bullet = b.GetComponent<Bullet>();
        if (bullet != null)
        {
            bullet.speed += bulletSpeedBonus;
            bullet.SetOwnerStats(stats);
            bullet.Fire(dir);
        }
    }
}