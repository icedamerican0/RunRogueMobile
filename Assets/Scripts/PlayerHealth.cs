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

    void Awake()
    {
        currentHP = maxHP;
        sr = GetComponent<SpriteRenderer>();

        if (sr != null)
            originalColor = sr.color;

        UpdateHPUI();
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