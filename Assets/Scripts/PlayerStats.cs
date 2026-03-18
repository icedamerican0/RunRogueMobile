using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance;

    [Header("Passive Levels")]
    public int attackLevel = 0;
    public int attackSpeedLevel = 0;
    public int rangeLevel = 0;
    public int maxHealthLevel = 0;
    public int regenLevel = 0;
    public int xpGainLevel = 0;
    public int magnetLevel = 0;
    public int critLevel = 0;

    [Header("Passive Values Per Level")]
    public float attackPerLevel = 0.20f;
    public float attackSpeedPerLevel = 0.15f;
    public float rangePerLevel = 0.12f;
    public int maxHealthPerLevel = 2;
    public float regenPerLevel = 0.5f;
    public float xpGainPerLevel = 0.20f;
    public float magnetPerLevel = 1.0f;
    public float critChancePerLevel = 0.05f;
    public float critDamageMultiplier = 2.0f;

    void Awake()
    {
        Instance = this;
    }

    public void ApplyPassive(string passiveId)
    {
        switch (passiveId)
        {
            case "Passive_Attack":
                attackLevel++;
                Debug.Log("[PlayerStats] Attack Up -> Lv " + attackLevel);
                break;

            case "Passive_AttackSpeed":
                attackSpeedLevel++;
                Debug.Log("[PlayerStats] Attack Speed Up -> Lv " + attackSpeedLevel);
                break;

            case "Passive_Range":
                rangeLevel++;
                Debug.Log("[PlayerStats] Range Up -> Lv " + rangeLevel);
                break;

            case "Passive_MaxHP":
                maxHealthLevel++;
                Debug.Log("[PlayerStats] Max HP Up -> Lv " + maxHealthLevel);
                RefreshHealthStats();
                break;

            case "Passive_Regen":
                regenLevel++;
                Debug.Log("[PlayerStats] HP Regen -> Lv " + regenLevel);
                break;

            case "Passive_XP":
                xpGainLevel++;
                Debug.Log("[PlayerStats] XP Gain -> Lv " + xpGainLevel);
                break;

            case "Passive_Magnet":
                magnetLevel++;
                Debug.Log("[PlayerStats] Magnet Up -> Lv " + magnetLevel);
                break;

            case "Passive_Crit":
                critLevel++;
                Debug.Log("[PlayerStats] Crit Up -> Lv " + critLevel);
                break;

            default:
                Debug.LogWarning("[PlayerStats] Unknown passive id: " + passiveId);
                break;
        }
    }

    void RefreshHealthStats()
    {
        PlayerHealth health = GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.RefreshMaxHPFromStats();
        }
    }

    public int GetPassiveLevel(string passiveId)
    {
        switch (passiveId)
        {
            case "Passive_Attack": return attackLevel;
            case "Passive_AttackSpeed": return attackSpeedLevel;
            case "Passive_Range": return rangeLevel;
            case "Passive_MaxHP": return maxHealthLevel;
            case "Passive_Regen": return regenLevel;
            case "Passive_XP": return xpGainLevel;
            case "Passive_Magnet": return magnetLevel;
            case "Passive_Crit": return critLevel;
        }

        return 0;
    }

    public float GetDamageMultiplier()
    {
        return 1f + attackLevel * attackPerLevel;
    }

    public float GetAttackSpeedMultiplier()
    {
        return 1f + attackSpeedLevel * attackSpeedPerLevel;
    }

    public float GetRangeMultiplier()
    {
        return 1f + rangeLevel * rangePerLevel;
    }

    public int GetBonusMaxHP()
    {
        return maxHealthLevel * maxHealthPerLevel;
    }

    public float GetRegenPerSecond()
    {
        return regenLevel * regenPerLevel;
    }

    public float GetXPMultiplier()
    {
        return 1f + xpGainLevel * xpGainPerLevel;
    }

    public float GetMagnetBonus()
    {
        return magnetLevel * magnetPerLevel;
    }

    public float GetCritChance()
    {
        return critLevel * critChancePerLevel;
    }

    public float GetCritDamageMultiplier()
    {
        return critDamageMultiplier;
    }

    public int GetCombatDamage(int baseDamage, bool canCrit = true)
    {
        bool dummyCrit;
        return GetCombatDamage(baseDamage, out dummyCrit, canCrit);
    }

    public int GetCombatDamage(int baseDamage, out bool isCritical, bool canCrit = true)
    {
        isCritical = false;

        float finalDamage = baseDamage * GetDamageMultiplier();

        if (canCrit && Random.value < GetCritChance())
        {
            isCritical = true;
            finalDamage *= GetCritDamageMultiplier();
        }

        return Mathf.Max(1, Mathf.RoundToInt(finalDamage));
    }
}