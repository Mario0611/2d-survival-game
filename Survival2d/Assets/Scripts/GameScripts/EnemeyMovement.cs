using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyFollow : MonoBehaviour
{
    [Header("Instellingen")]
    [SerializeField] private Transform player;     // sleep hier je Player-object in
    [SerializeField] private float moveSpeed = 2f; // loopsnelheid

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (player == null)
        {
            // Optioneel: automatisch de speler zoeken met tag "Player"
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    private void FixedUpdate()
    {
        if (player == null) return;

        // Alleen horizontale beweging
        Vector2 direction = new Vector2(player.position.x - transform.position.x, 0f).normalized;
        rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);

        // Optioneel: flip sprite zodat enemy naar speler kijkt
        if (direction.x != 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = -Mathf.Sign(direction.x) * Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
    }
}
