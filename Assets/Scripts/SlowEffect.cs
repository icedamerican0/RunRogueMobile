using System.Collections;
using UnityEngine;

public class SlowEffect : MonoBehaviour
{
    private EnemyAI2D enemyAI;
    private float originalSpeed;
    private Coroutine slowRoutine;

    void Awake()
    {
        enemyAI = GetComponent<EnemyAI2D>();
        if (enemyAI != null)
            originalSpeed = enemyAI.moveSpeed;
    }

    public void ApplySlow(float slowMultiplier, float duration)
    {
        if (enemyAI == null) return;

        if (slowRoutine != null)
            StopCoroutine(slowRoutine);

        slowRoutine = StartCoroutine(SlowRoutine(slowMultiplier, duration));
    }

    IEnumerator SlowRoutine(float slowMultiplier, float duration)
    {
        enemyAI.moveSpeed = originalSpeed * slowMultiplier;
        yield return new WaitForSeconds(duration);
        enemyAI.moveSpeed = originalSpeed;
        slowRoutine = null;
    }
}