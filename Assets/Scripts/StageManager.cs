using System.Collections;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    public static StageManager Instance;

    [Header("Current Stage")]
    public int currentStage = 1;

    [Header("References")]
    public EnemySpawner2D enemySpawner;
    public BossSpawner bossSpawner;
    public PlayerProgression playerProgression;

    [Header("Stage UI")]
    public GameObject stageClearPanel;
    public float stageClearShowTime = 1.8f;

    private bool stageClearProcessed = false;
    private bool transitioningStage = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartStage(currentStage);

        if (stageClearPanel != null)
        {
            stageClearPanel.SetActive(false);
        }
    }

    public void StartStage(int stage)
    {
        currentStage = stage;
        stageClearProcessed = false;
        transitioningStage = false;

        Debug.Log("[StageManager] 스테이지 시작: " + currentStage);

        if (enemySpawner != null)
        {
            enemySpawner.SetStage(currentStage);
        }
        else
        {
            Debug.LogWarning("[StageManager] enemySpawner 가 연결되지 않았습니다.");
        }

        if (bossSpawner != null)
        {
            bossSpawner.StartBossTimerForStage(currentStage);
        }
        else
        {
            Debug.LogWarning("[StageManager] bossSpawner 가 연결되지 않았습니다.");
        }

        if (stageClearPanel != null && stageClearPanel.activeSelf)
        {
            stageClearPanel.SetActive(false);
        }
    }

    public void OnBossSpawned()
    {
        Debug.Log("[StageManager] 보스 등장 처리");
    }

    public void OnBossDefeated()
    {
        if (stageClearProcessed) return;
        if (transitioningStage) return;

        stageClearProcessed = true;
        transitioningStage = true;

        Debug.Log("[StageManager] 보스 처치 / 스테이지 클리어");

        if (enemySpawner != null)
        {
            enemySpawner.ClearAllNormalEnemies();
        }

        StartCoroutine(StageClearFlow());
    }

    IEnumerator StageClearFlow()
    {
        if (stageClearPanel != null)
        {
            stageClearPanel.SetActive(true);
        }

        // 게임을 멈춰도 패널은 실제 시간으로 잠깐 보여주기
        Time.timeScale = 0f;

        yield return new WaitForSecondsRealtime(stageClearShowTime);

        if (stageClearPanel != null)
        {
            stageClearPanel.SetActive(false);
        }

        Time.timeScale = 1f;

        currentStage++;
        StartStage(currentStage);

        // 스테이지 클리어 보상: 무료 업그레이드 1회
        if (playerProgression != null)
        {
            playerProgression.ShowUpgradeNow();
        }
        else
        {
            Debug.LogWarning("[StageManager] playerProgression 이 연결되지 않았습니다.");
        }
    }

    public void GoToNextStage()
    {
        // 혹시 버튼 방식도 같이 쓰고 싶을 때 대비
        if (transitioningStage) return;

        transitioningStage = true;

        if (stageClearPanel != null)
        {
            stageClearPanel.SetActive(false);
        }

        Time.timeScale = 1f;

        currentStage++;
        StartStage(currentStage);

        if (playerProgression != null)
        {
            playerProgression.ShowUpgradeNow();
        }
    }

    public float GetEnemyHPMultiplier()
    {
        return 1f + (currentStage - 1) * 0.28f;
    }

    public float GetEnemySpeedMultiplier()
    {
        return 1f + (currentStage - 1) * 0.08f;
    }

    public float GetEnemyDamageMultiplier()
    {
        return 1f + (currentStage - 1) * 0.16f;
    }

    public float GetEnemyXPMultiplier()
    {
        return 1f + (currentStage - 1) * 0.30f;
    }

    public int GetExtraSpawnCount()
    {
        return Mathf.FloorToInt((currentStage - 1) * 0.7f);
    }

    public float GetSpawnIntervalMultiplier()
    {
        return Mathf.Max(0.45f, 1f - (currentStage - 1) * 0.10f);
    }

    public float GetBossHPMultiplier()
    {
        return 1f + (currentStage - 1) * 0.38f;
    }

    public float GetBossXPMultiplier()
    {
        return 1f + (currentStage - 1) * 0.45f;
    }
}