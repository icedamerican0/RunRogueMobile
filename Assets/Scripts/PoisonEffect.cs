using UnityEngine;

public class PoisonEffect : MonoBehaviour
{
    [Header("Runtime")]
    public bool isPoisoned = false;

    private Health health;
    private SpriteRenderer spriteRenderer;

    private float tickInterval = 0.5f;
    private float remainingDuration = 0f;
    private float tickTimer = 0f;

    private int baseTickDamage = 1;
    private int reapplyBonusDamage = 0;
    private int tickCount = 0;

    private Color originalColor;
    private bool hasOriginalColor = false;

    // 전염용 상태
    private bool isSpreadPoison = false;
    private bool hasSpreadOnDeath = false;
    private int maxTicks = -1; // -1이면 제한 없음

    [Header("Death Spread Settings")]
    public float deathSpreadRadius = 2.5f;
    public int deathSpreadTickCount = 3;
    public float deathSpreadTickInterval = 0.5f;
    public float deathSpreadDamageMultiplier = 0.5f;
    public bool allowSpreadFromSpreadPoison = false;

    void Awake()
    {
        health = GetComponent<Health>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
            hasOriginalColor = true;
        }
    }

    void Update()
    {
        if (!isPoisoned) return;
        if (health == null) return;

        remainingDuration -= Time.deltaTime;
        tickTimer += Time.deltaTime;

        if (tickTimer >= tickInterval)
        {
            tickTimer = 0f;
            ApplyPoisonTick();
        }

        if (remainingDuration <= 0f)
        {
            EndPoison();
        }
    }

    public void ApplyPoison(int newBaseTickDamage, float newTickInterval, float newDuration)
    {
        if (newBaseTickDamage < 1) newBaseTickDamage = 1;
        if (newTickInterval <= 0f) newTickInterval = 0.5f;
        if (newDuration <= 0f) newDuration = 1f;

        if (!isPoisoned)
        {
            isPoisoned = true;
            isSpreadPoison = false;

            baseTickDamage = newBaseTickDamage;
            tickInterval = newTickInterval;
            remainingDuration = newDuration;
            tickTimer = 0f;
            tickCount = 0;
            reapplyBonusDamage = 0;
            maxTicks = -1;
            hasSpreadOnDeath = false;

            ApplyPoisonVisual(true);

            Debug.Log("[PoisonEffect] 독 시작: " + gameObject.name);
        }
        else
        {
            // 일반 독 재적용: 지속시간 갱신 + 세기 증가
            remainingDuration = Mathf.Max(remainingDuration, newDuration);
            baseTickDamage = Mathf.Max(baseTickDamage, newBaseTickDamage);
            reapplyBonusDamage += 1;

            Debug.Log("[PoisonEffect] 독 재적용: " + gameObject.name + " / bonus " + reapplyBonusDamage);
        }
    }

    public void ApplySpreadPoison(int newBaseTickDamage, float newTickInterval, int tickLimit)
    {
        if (newBaseTickDamage < 1) newBaseTickDamage = 1;
        if (newTickInterval <= 0f) newTickInterval = 0.5f;
        if (tickLimit < 1) tickLimit = 3;

        float duration = newTickInterval * tickLimit + 0.05f;

        if (!isPoisoned)
        {
            isPoisoned = true;
            isSpreadPoison = true;

            baseTickDamage = newBaseTickDamage;
            tickInterval = newTickInterval;
            remainingDuration = duration;
            tickTimer = 0f;
            tickCount = 0;
            reapplyBonusDamage = 0;
            maxTicks = tickLimit;
            hasSpreadOnDeath = false;

            ApplyPoisonVisual(true);

            Debug.Log("[PoisonEffect] 전염 독 시작: " + gameObject.name);
        }
        else
        {
            // 이미 일반 독이 걸려 있으면 더 약한 전염 독으로 덮어쓰지 않음
            if (!isSpreadPoison)
            {
                return;
            }

            // 이미 전염 독 상태면 조금만 갱신
            baseTickDamage = Mathf.Max(baseTickDamage, newBaseTickDamage);
            tickInterval = newTickInterval;
            maxTicks = Mathf.Max(maxTicks, tickLimit);
            remainingDuration = Mathf.Max(remainingDuration, duration);

            Debug.Log("[PoisonEffect] 전염 독 갱신: " + gameObject.name);
        }
    }

    void ApplyPoisonTick()
    {
        if (health == null) return;

        tickCount++;

        int damageToApply;

        if (isSpreadPoison)
        {
            // 전염 독은 약하고 짧게
            // 예: 1,2,3 정도만 들어가게
            damageToApply = baseTickDamage + (tickCount - 1);
        }
        else
        {
            // 일반 독은 시간이 갈수록 강해짐 + 재적용 보너스
            damageToApply = baseTickDamage + (tickCount - 1) + reapplyBonusDamage;
        }

        damageToApply = Mathf.Max(1, damageToApply);
        health.TakeDamage(damageToApply);

        Debug.Log("[PoisonEffect] 틱 데미지: " + damageToApply + " / 대상: " + gameObject.name);

        if (maxTicks > 0 && tickCount >= maxTicks)
        {
            EndPoison();
        }
    }

    public void TrySpreadOnDeath()
    {
        if (!isPoisoned) return;
        if (hasSpreadOnDeath) return;

        // 전염 독은 다시 전염되지 않게
        if (isSpreadPoison && !allowSpreadFromSpreadPoison)
        {
            return;
        }

        hasSpreadOnDeath = true;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, deathSpreadRadius);

        foreach (Collider2D hit in hits)
        {
            if (hit == null) continue;
            if (hit.gameObject == gameObject) continue;
            if (!hit.CompareTag("Enemy")) continue;

            Health otherHealth = hit.GetComponent<Health>();
            if (otherHealth == null) continue;
            if (otherHealth.GetCurrentHP() <= 0) continue;

            PoisonEffect otherPoison = hit.GetComponent<PoisonEffect>();
            if (otherPoison == null)
            {
                otherPoison = hit.gameObject.AddComponent<PoisonEffect>();
            }

            int spreadDamage = Mathf.Max(1, Mathf.RoundToInt(baseTickDamage * deathSpreadDamageMultiplier));
            otherPoison.ApplySpreadPoison(spreadDamage, deathSpreadTickInterval, deathSpreadTickCount);
        }

        Debug.Log("[PoisonEffect] 죽음 전염 발생: " + gameObject.name);
    }

    void EndPoison()
    {
        isPoisoned = false;
        remainingDuration = 0f;
        tickTimer = 0f;
        tickCount = 0;
        reapplyBonusDamage = 0;
        maxTicks = -1;
        isSpreadPoison = false;

        ApplyPoisonVisual(false);

        Debug.Log("[PoisonEffect] 독 종료: " + gameObject.name);
    }

    void ApplyPoisonVisual(bool active)
    {
        if (spriteRenderer == null || !hasOriginalColor) return;

        if (active)
        {
            spriteRenderer.color = new Color(0.6f, 1f, 0.6f, originalColor.a);
        }
        else
        {
            spriteRenderer.color = originalColor;
        }
    }
}