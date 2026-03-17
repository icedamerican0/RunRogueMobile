using UnityEngine;

public class BossEnemy : MonoBehaviour
{
    public GameObject xpOrbPrefab;

    public int xpOrbCount = 12;
    public int xpPerOrb = 2;

    private BossHPUI bossHPUI;
    private Health myHealth;

    void Start()
    {
        bossHPUI = FindFirstObjectByType<BossHPUI>();
        myHealth = GetComponent<Health>();

        if (bossHPUI != null && myHealth != null)
        {
            bossHPUI.SetBoss(myHealth, myHealth.GetMaxHP());
        }

        if (StageManager.Instance != null)
        {
            StageManager.Instance.OnBossSpawned();
        }
    }

    public void OnBossDefeated()
    {
        if (xpOrbPrefab != null)
        {
            for (int i = 0; i < xpOrbCount; i++)
            {
                Vector2 offset = Random.insideUnitCircle * 1.5f;

                GameObject orb = Instantiate(
                    xpOrbPrefab,
                    (Vector2)transform.position + offset,
                    Quaternion.identity
                );

                XPOrb xp = orb.GetComponent<XPOrb>();
                if (xp != null)
                {
                    xp.xpAmount = xpPerOrb;
                }
            }
        }

        if (bossHPUI != null)
        {
            bossHPUI.ClearBoss();
        }

        if (StageManager.Instance != null)
        {
            StageManager.Instance.OnBossDefeated();
        }
    }
}