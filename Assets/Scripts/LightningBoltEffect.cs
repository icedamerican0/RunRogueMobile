using System.Collections;
using UnityEngine;

public class LightningBoltEffect : MonoBehaviour
{
    private LineRenderer lineRenderer;
    private float lifeTime = 0.12f;

    public static void CreateBolt(Vector3 start, Vector3 end, float width = 0.12f, float duration = 0.12f, int segments = 6, float randomness = 0.18f)
    {
        GameObject boltObj = new GameObject("LightningBoltEffect");
        LightningBoltEffect bolt = boltObj.AddComponent<LightningBoltEffect>();
        bolt.Setup(start, end, width, duration, segments, randomness);
    }

    void Setup(Vector3 start, Vector3 end, float width, float duration, int segments, float randomness)
    {
        lifeTime = duration;

        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.positionCount = segments;
        lineRenderer.startWidth = width;
        lineRenderer.endWidth = width * 0.65f;
        lineRenderer.useWorldSpace = true;
        lineRenderer.sortingOrder = 50;
        lineRenderer.numCapVertices = 4;
        lineRenderer.numCornerVertices = 4;

        Material mat = CreateRuntimeMaterial();
        if (mat != null)
        {
            lineRenderer.material = mat;
        }

        Color startColor = new Color(0.7f, 0.95f, 1f, 1f);
        Color endColor = new Color(0.3f, 0.7f, 1f, 0.85f);

        lineRenderer.startColor = startColor;
        lineRenderer.endColor = endColor;

        Vector3[] points = new Vector3[segments];

        for (int i = 0; i < segments; i++)
        {
            float t = (float)i / (segments - 1);
            Vector3 point = Vector3.Lerp(start, end, t);

            if (i != 0 && i != segments - 1)
            {
                Vector2 offset = Random.insideUnitCircle * randomness;
                point += new Vector3(offset.x, offset.y, 0f);
            }

            points[i] = point;
        }

        lineRenderer.SetPositions(points);

        StartCoroutine(FadeAndDestroy());
    }

    Material CreateRuntimeMaterial()
    {
        Shader shader = Shader.Find("Sprites/Default");

        if (shader == null)
        {
            shader = Shader.Find("Unlit/Color");
        }

        if (shader == null)
        {
            Debug.LogWarning("[LightningBoltEffect] 사용할 셰이더를 찾지 못했습니다.");
            return null;
        }

        return new Material(shader);
    }

    IEnumerator FadeAndDestroy()
    {
        float timer = 0f;

        Color originalStart = lineRenderer.startColor;
        Color originalEnd = lineRenderer.endColor;

        while (timer < lifeTime)
        {
            timer += Time.deltaTime;
            float t = timer / lifeTime;
            float alpha = Mathf.Lerp(1f, 0f, t);

            lineRenderer.startColor = new Color(originalStart.r, originalStart.g, originalStart.b, alpha);
            lineRenderer.endColor = new Color(originalEnd.r, originalEnd.g, originalEnd.b, alpha * 0.85f);

            yield return null;
        }

        Destroy(gameObject);
    }
}