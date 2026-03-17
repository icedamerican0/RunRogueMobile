using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    public float speed = 15f;
    public int damage = 1;
    public float lifeTime = 1.2f;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    // AutoShooter가 이 함수를 호출해서 "발사" 시킴
    public void Fire(Vector2 dir)
    {
        dir = dir.normalized;
        rb.linearVelocity = dir * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;

        Health h = other.GetComponent<Health>();
        if (h != null) h.TakeDamage(damage);

        Destroy(gameObject);
    }
}