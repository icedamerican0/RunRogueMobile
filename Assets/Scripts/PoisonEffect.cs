using System.Collections;
using UnityEngine;

public class PoisonEffect : MonoBehaviour
{
    private Coroutine poisonRoutine;

    public void ApplyPoison(int tickDamage, float tickInterval, float duration)
    {
        if (poisonRoutine != null)
            StopCoroutine(poisonRoutine);

        poisonRoutine = StartCoroutine(PoisonRoutine(tickDamage, tickInterval, duration));
    }

    IEnumerator PoisonRoutine(int tickDamage, float tickInterval, float duration)
    {
        float timer = 0f;

        while (timer < duration)
        {
            Health h = GetComponent<Health>();
            if (h != null)
            {
                h.TakeDamage(tickDamage);
            }

            yield return new WaitForSeconds(tickInterval);
            timer += tickInterval;
        }

        poisonRoutine = null;
    }
}