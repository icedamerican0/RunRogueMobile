using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeUI : MonoBehaviour
{
    public GameObject panel;

    public Button option1;
    public Button option2;
    public Button option3;

    public TMP_Text option1Text;
    public TMP_Text option2Text;
    public TMP_Text option3Text;

    public WeaponManager weaponManager;

    private List<WeaponChoiceData> currentChoices = new List<WeaponChoiceData>();
    private bool isOpen = false;

    void Start()
    {
        panel.SetActive(false);
    }

    public void ShowUpgrade()
    {
        if (weaponManager == null)
        {
            Debug.LogError("WeaponManager 연결 안 됨!");
            return;
        }

        currentChoices = weaponManager.GetUpgradeChoices();

        panel.SetActive(true);
        isOpen = true;

        // ✅ 선택창이 뜨면 게임 멈춤
        Time.timeScale = 0f;

        option1.gameObject.SetActive(false);
        option2.gameObject.SetActive(false);
        option3.gameObject.SetActive(false);

        if (currentChoices.Count > 0)
        {
            option1.gameObject.SetActive(true);
            option1Text.text = currentChoices[0].label;
        }

        if (currentChoices.Count > 1)
        {
            option2.gameObject.SetActive(true);
            option2Text.text = currentChoices[1].label;
        }

        if (currentChoices.Count > 2)
        {
            option3.gameObject.SetActive(true);
            option3Text.text = currentChoices[2].label;
        }

        option1.onClick.RemoveAllListeners();
        option2.onClick.RemoveAllListeners();
        option3.onClick.RemoveAllListeners();

        option1.onClick.AddListener(() => SelectChoice(0));
        option2.onClick.AddListener(() => SelectChoice(1));
        option3.onClick.AddListener(() => SelectChoice(2));
    }

    void SelectChoice(int index)
    {
        if (!isOpen) return;
        if (index < 0 || index >= currentChoices.Count) return;

        currentChoices[index].action?.Invoke();
        HideUpgrade();
    }

    public void HideUpgrade()
    {
        isOpen = false;
        panel.SetActive(false);

        // ✅ 선택이 끝나면 다시 진행
        Time.timeScale = 1f;
    }
}