using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMotor2D : MonoBehaviour
{
    public VirtualJoystick joystick;
    public float moveSpeed = 5f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
    }

    void FixedUpdate()
    {
        if (joystick == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 dir = joystick.Direction;
        Vector2 velocity = dir * moveSpeed;
        rb.linearVelocity = velocity;
    }
}