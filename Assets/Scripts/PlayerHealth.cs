using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHP = 10;
    public int currentHP;

    public GameOverUI gameOverUI;

    [Header("HP UI")]
    public Image hpFillImage;

    private SpriteRenderer sr;
    private Color originalColor;

    private PlayerStats stats;
    private int baseMaxHP;
    private float regenBuffer = 0f;

    void Awake()
    {
        baseMaxHP = maxHP;
        currentHP = maxHP;

        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            originalColor = sr.color;

        stats = GetComponent<PlayerStats>();

        RefreshMaxHPFromStats();
        UpdateHPUI();
    }

    void Update()
    {
        HandleRegen();
    }

    void HandleRegen()
    {
        if (stats == null) return;
        if (currentHP >= maxHP) return;

        float regenPerSecond = stats.GetRegenPerSecond();
        if (regenPerSecond <= 0f) return;

        regenBuffer += regenPerSecond * Time.deltaTime;

        if (regenBuffer >= 1f)
        {
            int healAmount = Mathf.FloorToInt(regenBuffer);
            regenBuffer -= healAmount;
            Heal(healAmount);
        }
    }

    public void RefreshMaxHPFromStats()
    {
        int oldMaxHP = maxHP;

        int bonusHP = 0;
        if (stats != null)
            bonusHP = stats.GetBonusMaxHP();

        maxHP = baseMaxHP + bonusHP;

        if (maxHP < 1)
            maxHP = 1;

        if (maxHP > oldMaxHP)
        {
            currentHP += (maxHP - oldMaxHP);
        }

        if (currentHP > maxHP)
            currentHP = maxHP;

        UpdateHPUI();

        Debug.Log("[PlayerHealth] MaxHP 갱신 -> " + maxHP + " / CurrentHP -> " + currentHP);
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        if (currentHP < 0) currentHP = 0;

        Debug.Log("플레이어 데미지! 현재 HP: " + currentHP);

        UpdateHPUI();

        if (sr != null)
            StartCoroutine(HitFlash());

        if (currentHP <= 0)
            Die();
    }

    public void HealToFull()
    {
        RefreshMaxHPFromStats();
        currentHP = maxHP;
        Debug.Log("레벨업 풀회복! 현재 HP: " + currentHP);
        UpdateHPUI();
    }

    public void Heal(int amount)
    {
        currentHP += amount;
        if (currentHP > maxHP) currentHP = maxHP;
        UpdateHPUI();
    }

    void UpdateHPUI()
    {
        if (hpFillImage != null)
        {
            hpFillImage.fillAmount = (float)currentHP / maxHP;
        }
    }

    IEnumerator HitFlash()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = originalColor;
    }

    void Die()
    {
        Debug.Log("플레이어 사망!");

        if (gameOverUI != null)
            gameOverUI.ShowGameOver();

        gameObject.SetActive(false);
    }
}