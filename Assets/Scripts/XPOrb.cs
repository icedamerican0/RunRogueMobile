using UnityEngine;

public class XPOrb : MonoBehaviour
{
    public int xpAmount = 1;

    public float baseAttractDistance = 3f;
    public float moveSpeed = 6f;

    private Transform player;
    private PlayerMagnet playerMagnet;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerMagnet = p.GetComponent<PlayerMagnet>();
        }
    }

    void Update()
    {
        if (player == null) return;

        float bonusDistance = 0f;
        if (playerMagnet != null)
            bonusDistance = playerMagnet.GetCurrentMagnetBonus();

        float currentAttractDistance = baseAttractDistance + bonusDistance;

        float dist = Vector2.Distance(transform.position, player.position);

        if (dist <= currentAttractDistance)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                player.position,
                moveSpeed * Time.deltaTime
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerProgression prog = other.GetComponent<PlayerProgression>();
        if (prog != null)
        {
            prog.AddXP(xpAmount);
        }

        Destroy(gameObject);
    }
}