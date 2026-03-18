using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHP = 3;
    private int currentHP;

    [Header("Normal XP Drop")]
    public GameObject xpOrbPrefab;
    public int xpDropAmount = 1;

    [Header("Damage Number")]
    public bool showDamageNumbers = true;
    public Vector3 damageNumberOffset = new Vector3(0f, 0.7f, 0f);

    private bool suppressDrop = false;
    private bool isDead = false;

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

    public void SetMaxHPAndFullHeal(int newMaxHP)
    {
        maxHP = Mathf.Max(1, newMaxHP);
        currentHP = maxHP;
    }

    public void SetXPDropAmount(int newXPDropAmount)
    {
        xpDropAmount = Mathf.Max(1, newXPDropAmount);
    }

    public void TakeDamage(int damage)
    {
        TakeDamage(damage, false, true);
    }

    public void TakeDamage(int damage, bool isCritical)
    {
        TakeDamage(damage, isCritical, true);
    }

    public void TakeDamage(int damage, bool isCritical, bool showNumber)
    {
        if (damage <= 0) return;
        if (isDead) return;

        currentHP -= damage;

        if (showDamageNumbers && showNumber)
        {
            DamageNumberVisual.Create(transform.position + damageNumberOffset, damage, isCritical);
        }

        if (currentHP <= 0)
        {
            currentHP = 0;
            Die();
        }
    }

    public void ForceDespawnWithoutDrop()
    {
        suppressDrop = true;
        isDead = true;
        Destroy(gameObject);
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        BossEnemy boss = GetComponent<BossEnemy>();
        PoisonEffect poison = GetComponent<PoisonEffect>();

        if (!suppressDrop && poison != null)
        {
            poison.TrySpreadOnDeath();
        }

        if (!suppressDrop && boss == null && xpOrbPrefab != null && xpDropAmount > 0)
        {
            GameObject orb = Instantiate(xpOrbPrefab, transform.position, Quaternion.identity);
            XPOrb xp = orb.GetComponent<XPOrb>();
            if (xp != null)
            {
                xp.xpAmount = xpDropAmount;
            }
        }

        if (!suppressDrop && boss != null)
        {
            boss.OnBossDefeated();
        }

        Destroy(gameObject);
    }
}