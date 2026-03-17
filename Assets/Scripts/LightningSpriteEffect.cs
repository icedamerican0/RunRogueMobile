using UnityEngine;

public class LightningSpriteEffect : MonoBehaviour
{
    public float lifeTime = 0.15f;

    private SpriteRenderer sr;
    private float timer;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void Setup(Vector3 targetPos)
    {
        // 적 중심보다 약간 위에 두고 세로 번개처럼 보이게
        transform.position = targetPos + Vector3.up * 2f;

        // 약간 랜덤하게 흔들리게
        float randomX = Random.Range(-0.15f, 0.15f);
        transform.position += new Vector3(randomX, 0f, 0f);

        timer = lifeTime;

        if (sr != null)
        {
            Color c = sr.color;
            c.a = 1f;
            sr.color = c;
        }
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (sr != null)
        {
            Color c = sr.color;
            c.a = Mathf.Clamp01(timer / lifeTime);
            sr.color = c;
        }

        if (timer <= 0f)
        {
            Destroy(gameObject);
        }
    }
}