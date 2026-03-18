using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeUI : MonoBehaviour
{
    [Header("Main Panel")]
    public GameObject panel;

    [Header("Option Buttons")]
    public Button[] buttons;

    [Header("Option Texts (TMP)")]
    public TMP_Text[] buttonTexts;

    void Start()
    {
        if (panel != null)
        {
            panel.SetActive(false);
        }
        else
        {
            Debug.LogWarning("[UpgradeUI] panel is not assigned.");
        }
    }

    public void ShowUpgrade()
    {
        if (panel == null)
        {
            Debug.LogError("[UpgradeUI] panel is missing.");
            return;
        }

        if (WeaponManager.Instance == null)
        {
            Debug.LogError("[UpgradeUI] WeaponManager.Instance is null.");
            return;
        }

        if (buttons == null || buttons.Length < 3)
        {
            Debug.LogError("[UpgradeUI] buttons array is not assigned correctly.");
            return;
        }

        if (buttonTexts == null || buttonTexts.Length < 3)
        {
            Debug.LogError("[UpgradeUI] buttonTexts array is not assigned correctly.");
            return;
        }

        panel.SetActive(true);
        Time.timeScale = 0f;

        List<string> choices = WeaponManager.Instance.GetUpgradeChoices();

        for (int i = 0; i < buttons.Length; i++)
        {
            if (i < choices.Count)
            {
                string choice = choices[i];

                buttons[i].gameObject.SetActive(true);
                buttonTexts[i].text = GetDisplayText(choice);

                buttons[i].onClick.RemoveAllListeners();
                buttons[i].onClick.AddListener(() => OnSelect(choice));
            }
            else
            {
                buttons[i].gameObject.SetActive(false);
            }
        }
    }

    void OnSelect(string choice)
    {
        Debug.Log("[UpgradeUI] selected: " + choice);

        if (choice.EndsWith("_Upgrade"))
        {
            string weaponName = choice.Replace("_Upgrade", "");
            WeaponManager.Instance.SelectWeapon(weaponName);
        }
        else if (choice.StartsWith("Passive_"))
        {
            ApplyPassive(choice);
        }
        else
        {
            WeaponManager.Instance.SelectWeapon(choice);
        }

        CloseUI();
    }

    void ApplyPassive(string passive)
    {
        PlayerStats stats = FindFirstObjectByType<PlayerStats>();
        if (stats == null)
        {
            Debug.LogError("[UpgradeUI] PlayerStats not found.");
            return;
        }

        stats.ApplyPassive(passive);
    }

    void CloseUI()
    {
        if (panel != null)
        {
            panel.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    string GetDisplayText(string choice)
    {
        PlayerStats stats = FindFirstObjectByType<PlayerStats>();

        switch (choice)
        {
            case "Fire":
                return "Fire Unlock\nAOE Attack";
            case "Ice":
                return "Ice Unlock\nSlow / Freeze";
            case "Lightning":
                return "Lightning Unlock\nChain Attack";
            case "Poison":
                return "Poison Unlock\nDOT Damage";
            case "Fist":
                return "Fist Unlock\nHeavy Hit";
            case "Sword":
                return "Sword Unlock\nMulti Hit";

            case "Fire_Upgrade":
                return "Fire Upgrade";
            case "Ice_Upgrade":
                return "Ice Upgrade";
            case "Lightning_Upgrade":
                return "Lightning Upgrade";
            case "Poison_Upgrade":
                return "Poison Upgrade";
            case "Fist_Upgrade":
                return "Fist Upgrade";
            case "Sword_Upgrade":
                return "Sword Upgrade";
            case "SteamExplosion_Upgrade":
                return "Steam Explosion\nUpgrade";
            case "ToxicFrost_Upgrade":
                return "Toxic Frost\nUpgrade";
            case "PlasmaExplosion_Upgrade":
                return "Plasma Explosion\nUpgrade";

            case "Passive_Attack":
                return "Attack Up\nLv " + GetPassiveLevel(stats, "Passive_Attack");
            case "Passive_AttackSpeed":
                return "Attack Speed Up\nLv " + GetPassiveLevel(stats, "Passive_AttackSpeed");
            case "Passive_Range":
                return "Range Up\nLv " + GetPassiveLevel(stats, "Passive_Range");
            case "Passive_MaxHP":
                return "Max HP Up\nLv " + GetPassiveLevel(stats, "Passive_MaxHP");
            case "Passive_Regen":
                return "HP Regen\nLv " + GetPassiveLevel(stats, "Passive_Regen");
            case "Passive_XP":
                return "XP Gain\nLv " + GetPassiveLevel(stats, "Passive_XP");
            case "Passive_Magnet":
                return "Magnet Up\nLv " + GetPassiveLevel(stats, "Passive_Magnet");
            case "Passive_Crit":
                return "Crit Up\nLv " + GetPassiveLevel(stats, "Passive_Crit");
        }

        return choice;
    }

    int GetPassiveLevel(PlayerStats stats, string passiveId)
    {
        if (stats == null) return 0;
        return stats.GetPassiveLevel(passiveId);
    }
}