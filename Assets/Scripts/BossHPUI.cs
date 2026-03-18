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
        {
            panel.SetActive(false);
        }
        else
        {
            Debug.LogWarning("[BossHPUI] panel 이 연결되지 않았습니다.");
        }

        if (fillImage == null)
        {
            Debug.LogWarning("[BossHPUI] fillImage 가 연결되지 않았습니다.");
        }
    }

    void Update()
    {
        if (currentBossHealth == null)
        {
            if (panel != null && panel.activeSelf)
            {
                panel.SetActive(false);
            }
            return;
        }

        if (fillImage != null && currentBossMaxHP > 0)
        {
            float ratio = (float)currentBossHealth.GetCurrentHP() / currentBossMaxHP;
            ratio = Mathf.Clamp01(ratio);
            fillImage.fillAmount = ratio;
        }

        if (currentBossHealth.GetCurrentHP() <= 0)
        {
            ClearBoss();
        }
    }

    public void SetBoss(Health bossHealth)
    {
        if (bossHealth == null)
        {
            Debug.LogWarning("[BossHPUI] SetBoss 호출됐지만 bossHealth 가 null 입니다.");
            return;
        }

        currentBossHealth = bossHealth;
        currentBossMaxHP = bossHealth.GetMaxHP();

        if (panel != null)
        {
            panel.SetActive(true);
        }

        if (fillImage != null)
        {
            fillImage.fillAmount = 1f;
        }

        Debug.Log("[BossHPUI] 보스 체력바 표시 시작");
    }

    public void ClearBoss()
    {
        currentBossHealth = null;
        currentBossMaxHP = 0;

        if (panel != null)
        {
            panel.SetActive(false);
        }

        Debug.Log("[BossHPUI] 보스 체력바 숨김");
    }
}