using System.Collections;
using UnityEngine;
using TMPro;

public class StageManager : MonoBehaviour
{
    public static StageManager Instance;

    public int currentStage = 1;
    public bool bossAlive = false;
    public bool stageCleared = false;

    [Header("UI")]
    public GameObject stageClearPanel;
    public TMP_Text stageClearText;

    [Header("Timing")]
    public float nextStageDelay = 2.0f;

    private EnemySpawner2D enemySpawner;
    private BossSpawner bossSpawner;
    private PlayerProgression playerProgression;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Start()
    {
        enemySpawner = FindFirstObjectByType<EnemySpawner2D>();
        bossSpawner = FindFirstObjectByType<BossSpawner>();
        playerProgression = FindFirstObjectByType<PlayerProgression>();

        if (stageClearPanel != null)
            stageClearPanel.SetActive(false);

        StartStage(currentStage);
    }

    public void StartStage(int stage)
    {
        stageCleared = false;
        bossAlive = false;

        Debug.Log("Stage " + stage + " 시작!");

        if (enemySpawner != null)
            enemySpawner.SetStage(stage);

        if (bossSpawner != null)
            bossSpawner.StartBossTimerForStage(stage);
    }

    public void OnBossSpawned()
    {
        bossAlive = true;
    }

    public void OnBossDefeated()
    {
        if (stageCleared) return; // 중복 방지

        bossAlive = false;
        stageCleared = true;

        Debug.Log("Stage " + currentStage + " 클리어!");

        StartCoroutine(StageClearRoutine());
    }

    IEnumerator StageClearRoutine()
    {
        // 1. 일반 몹 삭제 (XP 드랍 없이)
        if (enemySpawner != null)
            enemySpawner.ClearAllNormalEnemies();

        // 2. Stage Clear 알림
        if (stageClearPanel != null)
            stageClearPanel.SetActive(true);

        if (stageClearText != null)
            stageClearText.text = "STAGE " + currentStage + " CLEAR";

        // 게임은 멈추지 않음
        yield return new WaitForSeconds(nextStageDelay);

        if (stageClearPanel != null)
            stageClearPanel.SetActive(false);

        // 3. 다음 스테이지 시작
        currentStage++;
        StartStage(currentStage);

        // 4. 무료 1레벨업 + 업그레이드 팝업
        if (playerProgression != null)
        {
            playerProgression.ForceLevelUpNoPopup();
            playerProgression.ShowUpgradeNow();
        }
    }

    public float GetEnemyHPMultiplier()
    {
        return 1f + (currentStage - 1) * 0.4f;
    }

    public float GetEnemySpeedMultiplier()
    {
        return 1f + (currentStage - 1) * 0.12f;
    }

    public float GetEnemyDamageMultiplier()
    {
        return 1f + (currentStage - 1) * 0.2f;
    }

    public float GetBossHPMultiplier()
    {
        return 1f + (currentStage - 1) * 0.7f;
    }
}