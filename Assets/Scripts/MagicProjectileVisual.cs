using System.Collections;
using UnityEngine;

public class MagicProjectileVisual : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Vector3 startPos;
    private Vector3 endPos;
    private float lifeTime;
    private Vector3 startScale;
    private Color startColor;
    private bool useArc = false;
    private float arcHeight = 0.4f;

    public static void CreateFireProjectile(Vector3 from, Vector3 to, float size = 0.45f, float duration = 0.16f)
    {
        GameObject obj = new GameObject("FireProjectileVisual");
        MagicProjectileVisual visual = obj.AddComponent<MagicProjectileVisual>();
        visual.Setup(from, to, new Color(1f, 0.45f, 0.1f, 0.95f), size, duration, true, 0.18f);
    }

    public static void CreateIceProjectile(Vector3 from, Vector3 to, float size = 0.42f, float duration = 0.18f)
    {
        GameObject obj = new GameObject("IceProjectileVisual");
        MagicProjectileVisual visual = obj.AddComponent<MagicProjectileVisual>();
        visual.Setup(from, to, new Color(0.65f, 0.9f, 1f, 0.95f), size, duration, false, 0f);
    }

    public static void CreatePoisonProjectile(Vector3 from, Vector3 to, float size = 0.44f, float duration = 0.18f)
    {
        GameObject obj = new GameObject("PoisonProjectileVisual");
        MagicProjectileVisual visual = obj.AddComponent<MagicProjectileVisual>();
        visual.Setup(from, to, new Color(0.45f, 1f, 0.45f, 0.95f), size, duration, true, 0.12f);
    }

    void Setup(Vector3 from, Vector3 to, Color color, float size, float duration, bool arc, float arcValue)
    {
        startPos = from;
        endPos = to;
        lifeTime = Mathf.Max(0.05f, duration);
        useArc = arc;
        arcHeight = arcValue;

        transform.position = startPos;

        spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = CreateRuntimeSprite();
        spriteRenderer.sortingOrder = 45;
        spriteRenderer.color = color;

        transform.localScale = new Vector3(size, size, 1f);
        startScale = transform.localScale;
        startColor = spriteRenderer.color;

        StartCoroutine(FlyRoutine());
    }

    Sprite CreateRuntimeSprite()
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();

        return Sprite.Create(
            tex,
            new Rect(0, 0, 1, 1),
            new Vector2(0.5f, 0.5f),
            1f
        );
    }

    IEnumerator FlyRoutine()
    {
        float timer = 0f;

        while (timer < lifeTime)
        {
            timer += Time.deltaTime;
            float t = timer / lifeTime;

            Vector3 pos = Vector3.Lerp(startPos, endPos, t);

            if (useArc)
            {
                float arc = Mathf.Sin(t * Mathf.PI) * arcHeight;
                pos.y += arc;
            }

            transform.position = pos;

            Vector3 dir = (endPos - startPos).normalized;
            if (dir != Vector3.zero)
            {
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0f, 0f, angle);
            }

            transform.localScale = Vector3.Lerp(startScale, startScale * 0.8f, t);

            float alpha = Mathf.Lerp(startColor.a, 0f, t);
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

            yield return null;
        }

        Destroy(gameObject);
    }
}