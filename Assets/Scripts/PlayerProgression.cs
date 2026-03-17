using UnityEngine;

public class PlayerProgression : MonoBehaviour
{
    public int level = 1;
    public int currentXP = 0;
    public int xpToNext = 5;

    public UpgradeUI upgradeUI;
    public PlayerHealth playerHealth;

    public void AddXP(int amount)
    {
        currentXP += amount;

        while (currentXP >= xpToNext)
        {
            currentXP -= xpToNext;
            LevelUpAndShowUpgrade();
        }
    }

    public void ForceLevelUpNoPopup()
    {
        level++;
        xpToNext = Mathf.RoundToInt(xpToNext * 1.25f + 1);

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
        xpToNext = Mathf.RoundToInt(xpToNext * 1.25f + 1);

        if (playerHealth != null)
            playerHealth.HealToFull();

        if (upgradeUI != null)
            upgradeUI.ShowUpgrade();
    }
}