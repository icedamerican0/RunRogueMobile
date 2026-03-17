using System.Collections;
using UnityEngine;

public class BossDashPattern : MonoBehaviour
{
    [Header("References")]
    public EnemyAI2D enemyAI;
    public Rigidbody2D rb;
    public SpriteRenderer sr;

    [Header("Dash Timing")]
    public float dashCooldown = 4f;      // 돌진까지 기다리는 시간
    public float warningTime = 0.8f;     // 경고 시간
    public float dashDuration = 0.45f;   // 돌진 지속 시간
    public float dashSpeed = 10f;        // 돌진 속도

    [Header("Colors")]
    public Color normalColor = Color.white;
    public Color warningColor = Color.yellow;

    private Transform player;
    private bool isDashing = false;

    void Awake()
    {
        if (enemyAI == null) enemyAI = GetComponent<EnemyAI2D>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (sr == null) sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        if (sr != null) sr.color = normalColor;

        StartCoroutine(PatternLoop());
    }

    IEnumerator PatternLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(dashCooldown);

            if (player == null || isDashing) continue;

            yield return StartCoroutine(DoDashPattern());
        }
    }

    IEnumerator DoDashPattern()
    {
        isDashing = true;

        // 1. 추적 잠깐 멈춤
        if (enemyAI != null) enemyAI.enabled = false;
        if (rb != null) rb.linearVelocity = Vector2.zero;

        // 2. 플레이어 현재 위치 저장
        Vector2 targetPos = player.position;
        Vector2 dashDir = (targetPos - (Vector2)transform.position).normalized;

        // 3. 경고 연출
        if (sr != null) sr.color = warningColor;
        yield return new WaitForSeconds(warningTime);

        // 4. 돌진
        float timer = 0f;
        while (timer < dashDuration)
        {
            if (rb != null)
            {
                rb.linearVelocity = dashDir * dashSpeed;
            }
            else
            {
                transform.position += (Vector3)(dashDir * dashSpeed * Time.deltaTime);
            }

            timer += Time.deltaTime;
            yield return null;
        }

        // 5. 원래 상태 복귀
        if (rb != null) rb.linearVelocity = Vector2.zero;
        if (sr != null) sr.color = normalColor;
        if (enemyAI != null) enemyAI.enabled = true;

        isDashing = false;
    }
}