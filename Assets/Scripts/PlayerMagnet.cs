using UnityEngine;

public class PlayerMagnet : MonoBehaviour
{
    public float baseMagnetBonus = 0f;

    private PlayerStats stats;

    void Awake()
    {
        stats = GetComponent<PlayerStats>();
    }

    public float GetCurrentMagnetBonus()
    {
        float bonus = baseMagnetBonus;

        if (stats != null)
        {
            bonus += stats.GetMagnetBonus();
        }

        return bonus;
    }
}