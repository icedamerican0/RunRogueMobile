using UnityEngine;
using TMPro;
using System.Collections;

public class BossWarningUI : MonoBehaviour
{
    public GameObject warningTextObject;
    public float showDuration = 2f;

    public void ShowWarning()
    {
        StartCoroutine(ShowWarningRoutine());
    }

    IEnumerator ShowWarningRoutine()
    {
        if (warningTextObject != null)
        {
            warningTextObject.SetActive(true);
            yield return new WaitForSeconds(showDuration);
            warningTextObject.SetActive(false);
        }
    }
}