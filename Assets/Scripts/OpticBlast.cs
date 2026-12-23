using UnityEngine;

namespace LanternHollow
{
    public class OpticBlast : MonoBehaviour
    {
        [SerializeField] private float laserSpeed = 12.0f;
        public float LaserSpeed { get => laserSpeed; set => laserSpeed = value; }

        [SerializeField] private float lifetime = 2.0f;
        private float lifetimeTimer;

        private Rigidbody2D rb;
        private BoxCollider2D boxCollider;

        private void Awake()
        {
            // Cache components
            rb = GetComponent<Rigidbody2D>();
            boxCollider = GetComponent<BoxCollider2D>();

            // Configure Rigidbody2D as Kinematic
            if (rb != null)
            {
                rb.bodyType = RigidbodyType2D.Kinematic;
            }

            // Configure BoxCollider2D as Trigger
            if (boxCollider != null)
            {
                boxCollider.isTrigger = true;
            }

            // Initialize lifetime timer
            lifetimeTimer = lifetime;
        }

        private void Update()
        {
            // Decrease lifetime timer
            if (lifetimeTimer > 0)
            {
                lifetimeTimer -= Time.deltaTime;

                // Auto-destroy after lifetime expires
                if (lifetimeTimer <= 0)
                {
                    Destroy(gameObject);
                }
            }
        }

        // Call this method to set the direction and enable the projectile
        public void SetDirection(int direction)
        {
            // direction: 1 = right, -1 = left
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(direction * laserSpeed, 0f);
            }
            lifetimeTimer = lifetime; // Reset timer
        }

        // Trigger collision - detect impact with Enemy
        private void OnTriggerEnter2D(Collider2D collision)
        {
            // Detect impact with Enemy
            if (collision.CompareTag("Enemy"))
            {
                // Get EnemyController component and call TakeDamage
                EnemyController enemy = collision.GetComponent<EnemyController>();
                if (enemy != null)
                {
                    enemy.TakeDamage(1.0f);
                }

                // Immediately destroy the OpticBlast projectile
                Destroy(gameObject);
            }
            else
            {
                // Destroy projectile on collision with anything else
                Destroy(gameObject);
            }
        }
    }
}