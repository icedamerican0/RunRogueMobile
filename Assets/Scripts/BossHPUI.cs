using UnityEngine;
using UnityEngine.UI;

public class BossHPUI : MonoBehaviour
{
    public GameObject panel;
    public Image fillImage;

    private Health currentBossHealth;
    private int currentBossMaxHP;

    void Start()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    void Update()
    {
        if (currentBossHealth == null)
        {
            if (panel != null && panel.activeSelf)
                panel.SetActive(false);
            return;
        }

        if (fillImage != null)
        {
            float ratio = (float)currentBossHealth.GetCurrentHP() / currentBossMaxHP;
            fillImage.fillAmount = ratio;
        }
    }

    public void SetBoss(Health bossHealth, int maxHP)
    {
        currentBossHealth = bossHealth;
        currentBossMaxHP = maxHP;

        if (panel != null)
            panel.SetActive(true);
    }

    public void ClearBoss()
    {
        currentBossHealth = null;

        if (panel != null)
            panel.SetActive(false);
    }
}