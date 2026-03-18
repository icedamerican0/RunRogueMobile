using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMotor2D : MonoBehaviour
{
    public VirtualJoystick joystick;
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private PlayerStats stats;
    private float baseMoveSpeed;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        stats = GetComponent<PlayerStats>();
        baseMoveSpeed = moveSpeed;
    }

    void FixedUpdate()
    {
        if (joystick == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float speedMultiplier = 1f;
        if (stats != null)
        {
            // 이동속도는 일단 기존 moveSpeed를 base로 유지하고,
            // 나중에 별도 패시브가 추가되면 여기서 확장 가능
            speedMultiplier = 1f;
        }

        Vector2 dir = joystick.Direction;
        Vector2 velocity = dir * (baseMoveSpeed * speedMultiplier);
        rb.linearVelocity = velocity;
    }

    public void AddMoveSpeed(float amount)
    {
        baseMoveSpeed += amount;
        Debug.Log("[PlayerMotor2D] Move Speed 증가. 현재 baseMoveSpeed: " + baseMoveSpeed);
    }
}