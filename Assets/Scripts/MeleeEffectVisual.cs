using System.Collections;
using UnityEngine;

public class MeleeEffectVisual : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Vector3 startScale;
    private Color startColor;
    private float lifeTime = 0.15f;

    public static void CreatePunchEffect(Vector3 position, Vector3 direction, float size = 0.8f, float duration = 0.12f)
    {
        GameObject obj = new GameObject("PunchEffect");
        MeleeEffectVisual fx = obj.AddComponent<MeleeEffectVisual>();
        fx.SetupPunch(position, direction, size, duration);
    }

    public static void CreateSlashEffect(Vector3 position, Vector3 direction, float size = 1.2f, float duration = 0.15f)
    {
        GameObject obj = new GameObject("SlashEffect");
        MeleeEffectVisual fx = obj.AddComponent<MeleeEffectVisual>();
        fx.SetupSlash(position, direction, size, duration);
    }

    void SetupPunch(Vector3 position, Vector3 direction, float size, float duration)
    {
        lifeTime = duration;
        transform.position = position;

        spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = CreateRuntimeSprite();
        spriteRenderer.sortingOrder = 40;
        spriteRenderer.color = new Color(1f, 0.9f, 0.3f, 0.95f);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        transform.localScale = new Vector3(size, size * 0.45f, 1f);

        startScale = transform.localScale;
        startColor = spriteRenderer.color;

        StartCoroutine(PunchRoutine());
    }

    void SetupSlash(Vector3 position, Vector3 direction, float size, float duration)
    {
        lifeTime = duration;
        transform.position = position;

        spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = CreateRuntimeSprite();
        spriteRenderer.sortingOrder = 41;
        spriteRenderer.color = new Color(0.85f, 0.95f, 1f, 0.9f);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle + 35f);

        transform.localScale = new Vector3(size * 1.3f, size * 0.22f, 1f);

        startScale = transform.localScale;
        startColor = spriteRenderer.color;

        StartCoroutine(SlashRoutine());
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

    IEnumerator PunchRoutine()
    {
        float timer = 0f;
        Vector3 initialPos = transform.position;
        Vector3 dir = transform.right;

        while (timer < lifeTime)
        {
            timer += Time.deltaTime;
            float t = timer / lifeTime;

            transform.position = initialPos + dir * Mathf.Lerp(0f, 0.35f, t);
            transform.localScale = Vector3.Lerp(startScale, startScale * 1.25f, t);

            float alpha = Mathf.Lerp(startColor.a, 0f, t);
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

            yield return null;
        }

        Destroy(gameObject);
    }

    IEnumerator SlashRoutine()
    {
        float timer = 0f;
        float startRot = transform.eulerAngles.z - 35f;
        float endRot = startRot + 70f;

        while (timer < lifeTime)
        {
            timer += Time.deltaTime;
            float t = timer / lifeTime;

            float angle = Mathf.Lerp(startRot, endRot, t);
            transform.rotation = Quaternion.Euler(0f, 0f, angle);

            transform.localScale = Vector3.Lerp(startScale, startScale * 1.1f, t);

            float alpha = Mathf.Lerp(startColor.a, 0f, t);
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, alpha);

            yield return null;
        }

        Destroy(gameObject);
    }
}