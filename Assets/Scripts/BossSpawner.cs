using UnityEngine;

public class BossSpawner : MonoBehaviour
{
    public GameObject bossPrefab;

    public float bossSpawnTime = 60f;
    public float spawnRadius = 8f;
    public float minDistanceFromPlayer = 5f;

    private Transform player;
    private float timer;
    private bool bossSpawnedThisStage = false;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
        }
    }

    void Update()
    {
        if (player == null || bossPrefab == null) return;
        if (bossSpawnedThisStage) return;

        timer += Time.deltaTime;

        if (timer >= bossSpawnTime)
        {
            SpawnBoss();
            bossSpawnedThisStage = true;
        }
    }

    public void StartBossTimerForStage(int stage)
    {
        timer = 0f;
        bossSpawnedThisStage = false;

        bossSpawnTime = Mathf.Max(20f, 60f - (stage - 1) * 5f);
    }

    void SpawnBoss()
    {
        Vector2 center = player.position;
        Vector2 dir = Random.insideUnitCircle.normalized;
        float dist = Random.Range(minDistanceFromPlayer, spawnRadius);
        Vector2 spawnPos = center + dir * dist;

        GameObject boss = Instantiate(bossPrefab, spawnPos, Quaternion.identity);

        Health h = boss.GetComponent<Health>();
        if (h != null && StageManager.Instance != null)
        {
            float mult = StageManager.Instance.GetBossHPMultiplier();
            h.maxHP = Mathf.RoundToInt(h.maxHP * mult);
        }

        Debug.Log("보스 등장!");
    }
}