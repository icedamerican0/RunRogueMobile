using System.Collections;
using UnityEngine;
using TMPro;

public class DamageNumberVisual : MonoBehaviour
{
    private TextMeshPro textMesh;
    private float lifeTime = 0.55f;
    private Vector3 moveDirection;
    private float moveSpeed = 1.6f;
    private Color startColor;

    public static void Create(Vector3 worldPosition, int damage, bool isCritical)
    {
        GameObject obj = new GameObject(isCritical ? "CriticalDamageText" : "DamageText");
        DamageNumberVisual visual = obj.AddComponent<DamageNumberVisual>();
        visual.Setup(worldPosition, damage, isCritical);
    }

    void Setup(Vector3 worldPosition, int damage, bool isCritical)
    {
        transform.position = worldPosition;

        textMesh = gameObject.AddComponent<TextMeshPro>();
        textMesh.text = damage.ToString();
        textMesh.alignment = TextAlignmentOptions.Center;
        textMesh.fontSize = isCritical ? 6.5f : 4.8f;
        textMesh.outlineWidth = 0.2f;
        textMesh.textWrappingMode = TextWrappingModes.NoWrap;

        if (isCritical)
        {
            startColor = new Color(1f, 0.82f, 0.2f, 1f);
            textMesh.text = damage.ToString() + "!";
        }
        else
        {
            startColor = new Color(1f, 1f, 1f, 1f);
        }

        textMesh.color = startColor;
        textMesh.outlineColor = new Color(0f, 0f, 0f, 0.95f);

        MeshRenderer renderer = textMesh.GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            renderer.sortingOrder = 200;
        }

        float randomX = Random.Range(-0.35f, 0.35f);
        moveDirection = new Vector3(randomX, 1f, 0f).normalized;

        float scale = isCritical ? 1.15f : 0.9f;
        transform.localScale = Vector3.one * scale;

        StartCoroutine(FloatAndFade());
    }

    IEnumerator FloatAndFade()
    {
        float timer = 0f;

        while (timer < lifeTime)
        {
            timer += Time.deltaTime;
            float t = timer / lifeTime;

            transform.position += moveDirection * moveSpeed * Time.deltaTime;

            float alpha = Mathf.Lerp(1f, 0f, t);
            textMesh.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            textMesh.outlineColor = new Color(0f, 0f, 0f, alpha);

            if (Camera.main != null)
            {
                transform.rotation = Camera.main.transform.rotation;
            }

            yield return null;
        }

        Destroy(gameObject);
    }
}