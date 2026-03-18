using UnityEngine;
using System.Collections;

public class BossWarningUI : MonoBehaviour
{
    public GameObject warningTextObject;
    public float showDuration = 2f;

    private Coroutine currentRoutine;

    void Start()
    {
        if (warningTextObject != null)
        {
            warningTextObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning("[BossWarningUI] warningTextObject 가 연결되지 않았습니다.");
        }
    }

    public void ShowWarning()
    {
        if (currentRoutine != null)
        {
            StopCoroutine(currentRoutine);
        }

        currentRoutine = StartCoroutine(ShowWarningRoutine());
    }

    IEnumerator ShowWarningRoutine()
    {
        if (warningTextObject == null)
        {
            Debug.LogWarning("[BossWarningUI] warningTextObject 가 없어서 워닝을 띄울 수 없습니다.");
            yield break;
        }

        warningTextObject.SetActive(true);
        Debug.Log("[BossWarningUI] 보스 워닝 표시");

        yield return new WaitForSeconds(showDuration);

        warningTextObject.SetActive(false);
        currentRoutine = null;
    }
}