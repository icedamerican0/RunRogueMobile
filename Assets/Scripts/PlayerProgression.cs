using UnityEngine;

public class PlayerProgression : MonoBehaviour
{
    public int level = 1;
    public int currentXP = 0;
    public int xpToNext = 5;

    public UpgradeUI upgradeUI;
    public PlayerHealth playerHealth;

    private PlayerStats stats;

    void Awake()
    {
        stats = GetComponent<PlayerStats>();
    }

    public void AddXP(int amount)
    {
        int finalXP = amount;

        if (stats != null)
        {
            finalXP = Mathf.Max(1, Mathf.RoundToInt(amount * stats.GetXPMultiplier()));
        }

        currentXP += finalXP;
        Debug.Log("[PlayerProgression] XP 획득: +" + finalXP + " / 현재 XP: " + currentXP);

        while (currentXP >= xpToNext)
        {
            currentXP -= xpToNext;
            LevelUpAndShowUpgrade();
        }
    }

    public void ForceLevelUpNoPopup()
    {
        level++;

        // 기존보다 훨씬 완만한 성장
        xpToNext = Mathf.RoundToInt(xpToNext * 1.12f + 1f);

        if (playerHealth != null)
            playerHealth.HealToFull();
    }

    public void ShowUpgradeNow()
    {
        if (upgradeUI != null)
            upgradeUI.ShowUpgrade();
    }

    void LevelUpAndShowUpgrade()
    {
        level++;

        // 기존보다 훨씬 덜 빡세게 조정
        xpToNext = Mathf.RoundToInt(xpToNext * 1.12f + 1f);

        Debug.Log("[PlayerProgression] 현재 레벨: " + level + " / 다음 필요 XP: " + xpToNext);

        if (playerHealth != null)
            playerHealth.HealToFull();

        if (upgradeUI != null)
            upgradeUI.ShowUpgrade();
    }
}