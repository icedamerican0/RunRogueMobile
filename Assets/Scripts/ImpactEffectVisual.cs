using UnityEngine;

public class ImpactEffectVisual : MonoBehaviour
{
    float timer;
    float duration;

    SpriteRenderer sr;

    public static void CreateFireImpact(Vector3 pos, float size, float duration)
    {
        CreateImpact(pos, size, duration, new Color(1f, 0.4f, 0.1f, 1f));
    }

    public static void CreateIceImpact(Vector3 pos, float size, float duration)
    {
        CreateImpact(pos, size, duration, new Color(0.5f, 0.8f, 1f, 1f));
    }

    public static void CreatePoisonImpact(Vector3 pos, float size, float duration)
    {
        CreateImpact(pos, size, duration, new Color(0.4f, 1f, 0.3f, 1f));
    }

    public static void CreateLightningImpact(Vector3 pos, float size, float duration)
    {
        CreateImpact(pos, size, duration, new Color(1f, 1f, 0.2f, 1f));
    }

    static void CreateImpact(Vector3 pos, float size, float duration, Color color)
    {
        GameObject go = new GameObject("ImpactEffect");

        go.transform.position = pos;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GenerateCircleSprite();
        sr.color = color;

        go.transform.localScale = Vector3.one * size;

        ImpactEffectVisual effect = go.AddComponent<ImpactEffectVisual>();
        effect.duration = duration;
        effect.sr = sr;
    }

    void Update()
    {
        timer += Time.deltaTime;

        float t = timer / duration;

        if (sr != null)
        {
            Color c = sr.color;
            c.a = Mathf.Lerp(1f, 0f, t);
            sr.color = c;
        }

        transform.localScale *= 1f + Time.deltaTime * 2.5f;

        if (timer >= duration)
        {
            Destroy(gameObject);
        }
    }

    static Sprite GenerateCircleSprite()
    {
        int size = 64;
        Texture2D tex = new Texture2D(size, size);

        Color clear = new Color(0, 0, 0, 0);

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                float dx = x - size / 2;
                float dy = y - size / 2;

                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                if (dist <= size / 2)
                {
                    tex.SetPixel(x, y, Color.white);
                }
                else
                {
                    tex.SetPixel(x, y, clear);
                }
            }
        }

        tex.Apply();

        return Sprite.Create(
            tex,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f)
        );
    }
}