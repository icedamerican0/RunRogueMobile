using UnityEngine;

public class IceEffect : MonoBehaviour
{
    private EnemyAI2D enemyAI;
    private SpriteRenderer spriteRenderer;

    private float slowMultiplier = 0.7f;
    private float slowDuration = 2f;

    private float freezeDuration = 1.5f;

    private float slowTimer = 0f;
    private float freezeTimer = 0f;

    private int stackCount = 0;
    private int freezeThreshold = 3;

    private bool isSlowed = false;
    private bool isFrozen = false;

    private Color originalColor;
    private bool hasOriginalColor = false;

    void Awake()
    {
        enemyAI = GetComponent<EnemyAI2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
            hasOriginalColor = true;
        }
    }

    void Update()
    {
        HandleFreeze();
        HandleSlow();
    }

    public void ApplyIce(float slowMul, float slowDur)
    {
        if (isFrozen) return;

        slowMultiplier = slowMul;
        slowDuration = slowDur;

        slowTimer = slowDuration;
        stackCount++;

        if (!isSlowed)
        {
            isSlowed = true;
            ApplySlow();
        }

        // 일정 스택 이상이면 빙결
        if (stackCount >= freezeThreshold)
        {
            Freeze();
        }

        Debug.Log("[IceEffect] 슬로우 스택: " + stackCount);
    }

    void ApplySlow()
    {
        if (enemyAI != null)
        {
            enemyAI.SetSpeedMultiplier(slowMultiplier);
        }

        ApplyColor(new Color(0.6f, 0.9f, 1f)); // 하늘색
    }

    void HandleSlow()
    {
        if (!isSlowed || isFrozen) return;

        slowTimer -= Time.deltaTime;

        if (slowTimer <= 0f)
        {
            RemoveSlow();
        }
    }

    void RemoveSlow()
    {
        isSlowed = false;
        stackCount = 0;

        if (enemyAI != null)
        {
            enemyAI.SetSpeedMultiplier(1f);
        }

        RestoreColor();
    }

    void Freeze()
    {
        isFrozen = true;
        freezeTimer = freezeDuration;

        if (enemyAI != null)
        {
            enemyAI.SetSpeedMultiplier(0f);
        }

        ApplyColor(new Color(0.2f, 0.4f, 1f)); // 진한 파랑

        Debug.Log("[IceEffect] 빙결!");
    }

    void HandleFreeze()
    {
        if (!isFrozen) return;

        freezeTimer -= Time.deltaTime;

        if (freezeTimer <= 0f)
        {
            Unfreeze();
        }
    }

    void Unfreeze()
    {
        isFrozen = false;
        stackCount = 0;

        if (enemyAI != null)
        {
            enemyAI.SetSpeedMultiplier(1f);
        }

        RestoreColor();

        Debug.Log("[IceEffect] 빙결 해제");
    }

    void ApplyColor(Color c)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(c.r, c.g, c.b, originalColor.a);
        }
    }

    void RestoreColor()
    {
        if (spriteRenderer != null && hasOriginalColor)
        {
            spriteRenderer.color = originalColor;
        }
    }
}