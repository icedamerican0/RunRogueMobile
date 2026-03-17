using UnityEngine;

public class EnemySpawner2D : MonoBehaviour
{
    public GameObject[] enemyPrefabs;

    [Header("Spawn Area")]
    public float spawnRadius = 8f;
    public float minDistanceFromPlayer = 5f;

    [Header("Spawn Timing")]
    public float startSpawnInterval = 2.0f;
    public float minSpawnInterval = 0.3f;
    public float difficultyRamp = 0.05f;

    private Transform player;
    private float timer;
    private float elapsedTime;
    private int currentStage = 1;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
        }
    }

    public void SetStage(int stage)
    {
        currentStage = stage;
        elapsedTime = 0f;
        timer = 0f;
    }

    public void ClearAllNormalEnemies()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null) continue;

            // 보스는 남기고 일반 몹만 지움
            BossEnemy boss = enemy.GetComponent<BossEnemy>();
            if (boss != null) continue;

            Health h = enemy.GetComponent<Health>();
            if (h != null)
            {
                h.ForceDespawnWithoutDrop();
            }
            else
            {
                Destroy(enemy);
            }
        }
    }

    void Update()
    {
        if (player == null || enemyPrefabs == null || enemyPrefabs.Length == 0) return;

        elapsedTime += Time.deltaTime;

        float currentInterval = Mathf.Max(
            minSpawnInterval,
            startSpawnInterval - elapsedTime * difficultyRamp
        );

        timer += Time.deltaTime;

        if (timer >= currentInterval)
        {
            timer = 0f;
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        Vector2 center = player.position;
        Vector2 dir = Random.insideUnitCircle.normalized;
        float dist = Random.Range(minDistanceFromPlayer, spawnRadius);
        Vector2 spawnPos = center + dir * dist;

        GameObject selectedEnemy = GetRandomEnemyByTime();
        GameObject enemy = Instantiate(selectedEnemy, spawnPos, Quaternion.identity);

        ApplyStageScaling(enemy);
    }

    GameObject GetRandomEnemyByTime()
    {
        if (elapsedTime < 20f)
        {
            return enemyPrefabs[0];
        }
        else if (elapsedTime < 40f)
        {
            int index = Random.Range(0, Mathf.Min(2, enemyPrefabs.Length));
            return enemyPrefabs[index];
        }
        else
        {
            int index = Random.Range(0, enemyPrefabs.Length);
            return enemyPrefabs[index];
        }
    }

    void ApplyStageScaling(GameObject enemy)
    {
        if (StageManager.Instance == null) return;

        Health h = enemy.GetComponent<Health>();
        if (h != null)
        {
            h.maxHP = Mathf.RoundToInt(h.maxHP * StageManager.Instance.GetEnemyHPMultiplier());
        }

        EnemyAI2D ai = enemy.GetComponent<EnemyAI2D>();
        if (ai != null)
        {
            ai.moveSpeed *= StageManager.Instance.GetEnemySpeedMultiplier();
        }

        DamageOnContact dmg = enemy.GetComponent<DamageOnContact>();
        if (dmg != null)
        {
            dmg.damage = Mathf.RoundToInt(dmg.damage * StageManager.Instance.GetEnemyDamageMultiplier());
        }
    }
}