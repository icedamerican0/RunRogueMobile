using UnityEngine;

public class BossSpawner : MonoBehaviour
{
    public GameObject bossPrefab;

    [Header("Timing")]
    public float bossSpawnTime = 60f;
    public float warningBeforeSpawn = 2f;

    [Header("Spawn Area")]
    public float spawnRadius = 8f;
    public float minDistanceFromPlayer = 5f;

    private Transform player;
    private float timer;
    private bool bossSpawnedThisStage = false;
    private bool warningShownThisStage = false;

    private BossWarningUI bossWarningUI;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
        }

        bossWarningUI = FindFirstObjectByType<BossWarningUI>();
    }

    void Update()
    {
        if (player == null || bossPrefab == null) return;
        if (bossSpawnedThisStage) return;

        timer += Time.deltaTime;

        if (!warningShownThisStage && timer >= bossSpawnTime - warningBeforeSpawn)
        {
            warningShownThisStage = true;

            if (bossWarningUI != null)
            {
                bossWarningUI.ShowWarning();
            }
        }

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
        warningShownThisStage = false;

        bossSpawnTime = Mathf.Max(18f, 60f - (stage - 1) * 4f);

        Debug.Log("[BossSpawner] Stage " + stage + " 보스 타이머 시작 / spawnTime = " + bossSpawnTime);
    }

    void SpawnBoss()
    {
        Vector2 center = player.position;
        Vector2 dir = Random.insideUnitCircle.normalized;

        if (dir == Vector2.zero)
        {
            dir = Vector2.right;
        }

        float dist = Random.Range(minDistanceFromPlayer, spawnRadius);
        Vector2 spawnPos = center + dir * dist;

        GameObject boss = Instantiate(bossPrefab, spawnPos, Quaternion.identity);

        Health h = boss.GetComponent<Health>();
        if (h != null && StageManager.Instance != null)
        {
            float hpMult = StageManager.Instance.GetBossHPMultiplier();
            float xpMult = StageManager.Instance.GetBossXPMultiplier();

            int scaledHP = Mathf.RoundToInt(h.maxHP * hpMult);
            int scaledXP = Mathf.Max(1, Mathf.RoundToInt(h.xpDropAmount * xpMult));

            h.SetMaxHPAndFullHeal(scaledHP);
            h.SetXPDropAmount(scaledXP);
        }

        BossEnemy bossEnemy = boss.GetComponent<BossEnemy>();
        if (bossEnemy != null && StageManager.Instance != null)
        {
            bossEnemy.ScaleBossXP(StageManager.Instance.GetBossXPMultiplier());
        }

        Debug.Log("[BossSpawner] 보스 등장!");
    }
}