using UnityEngine;

public class PlayerMagnet : MonoBehaviour
{
    public float magnetBonus = 0f;

    public void IncreaseMagnet(float amount)
    {
        magnetBonus += amount;
        Debug.Log("XP 자석 증가! 현재 보너스: " + magnetBonus);
    }
}