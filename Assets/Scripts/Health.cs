using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHP = 3;
    private int currentHP;

    [Header("Normal XP Drop")]
    public GameObject xpOrbPrefab;
    public int xpDropAmount = 1;

    private bool suppressDrop = false;

    void Awake()
    {
        currentHP = maxHP;
    }

    public int GetCurrentHP()
    {
        return currentHP;
    }

    public int GetMaxHP()
    {
        return maxHP;
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;

        if (currentHP <= 0)
        {
            Die();
        }
    }

    public void ForceDespawnWithoutDrop()
    {
        suppressDrop = true;
        Destroy(gameObject);
    }

    void Die()
    {
        // 일반 XP 드랍
        if (!suppressDrop && xpOrbPrefab != null && xpDropAmount > 0)
        {
            GameObject orb = Instantiate(xpOrbPrefab, transform.position, Quaternion.identity);
            XPOrb xp = orb.GetComponent<XPOrb>();
            if (xp != null)
            {
                xp.xpAmount = xpDropAmount;
            }
        }

        // 보스면 추가 처리
        BossEnemy boss = GetComponent<BossEnemy>();
        if (!suppressDrop && boss != null)
        {
            boss.OnBossDefeated();
        }

        Destroy(gameObject);
    }
}