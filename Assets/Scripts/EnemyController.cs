using UnityEngine;
using UnityEngine.Serialization;

namespace LanternHollow
{
    /// <summary>
    /// Controls enemy behavior including movement, jumping, and taking damage.
    /// Notifies WaveManager when the enemy is destroyed.
    /// </summary>
    public class EnemyController : MonoBehaviour
    {
        private WaveManager waveManager;

        [SerializeField] private float health = 3f;
        public float Health { get => health; set => health = value; }

        [SerializeField] private bool isInvulnerable = false;
        public bool IsInvulnerable { get => isInvulnerable; set => isInvulnerable = value; }

        [SerializeField] private float moveSpeed = 1.8f;
        public float MoveSpeed { get => moveSpeed; set => moveSpeed = value; }

        [SerializeField] private float jumpForce = 5.5f;
        public float JumpForce { get => jumpForce; set => jumpForce = value; }

        [SerializeField] private bool isGrounded = false;
        public bool IsGrounded { get => isGrounded; set => isGrounded = value; }

        [SerializeField] private float attackCooldown = 0.5f;
        public float AttackCooldown { get => attackCooldown; set => attackCooldown = value; }

        [SerializeField] private float laserSpeed = 12f;
        public float LaserSpeed { get => laserSpeed; set => laserSpeed = value; }

        [SerializeField] private Sprite idleSprite;
        [SerializeField] private Sprite walkSprite;
        [SerializeField] private Sprite jumpSprite;
        [SerializeField] private Sprite attackSprite;

        private Transform playerTransform;
        private Rigidbody2D rb;
        private SpriteRenderer spriteRenderer;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            spriteRenderer = GetComponent<SpriteRenderer>();

            GameObject player = GameObject.FindGameObjectWithTag("Cyclops");
            if (player != null)
                playerTransform = player.transform;

            // Find WaveManager reference
            waveManager = FindObjectOfType<WaveManager>();
        }

        private void FixedUpdate()
        {
            if (playerTransform == null) return;

            float playerX = playerTransform.position.x;
            float enemyX = transform.position.x;
            float direction = Mathf.Sign(playerX - enemyX);

            rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);

            if (spriteRenderer != null)
            {
                if (direction > 0) spriteRenderer.flipX = false;
                else if (direction < 0) spriteRenderer.flipX = true;
            }

            UpdateSpriteState();

            CheckAndJump();
        }

        private void Update()
        {
            UpdateSpriteState();

            if (Health <= 0f)
            {
                EnemyDestroyed();
            }
        }

        public void TakeDamage(float amount)
        {
            health -= amount;
            if (health <= 0f)
            {
                EnemyDestroyed();
            }
        }

        private void EnemyDestroyed()
        {
            if (waveManager != null)
            {
                waveManager.EnemyDestroyed();
            }
            Destroy(gameObject);
        }

        private void UpdateSpriteState()
        {
            if (rb == null || spriteRenderer == null) return;
            float velocityX = Mathf.Abs(rb.linearVelocity.x);

            if (!IsGrounded)
            {
                if (jumpSprite != null) spriteRenderer.sprite = jumpSprite;
                return;
            }

            if (velocityX > 0.01f)
            {
                if (walkSprite != null) spriteRenderer.sprite = walkSprite;
            }
            else
            {
                if (idleSprite != null) spriteRenderer.sprite = idleSprite;
            }
        }

        private void CheckAndJump()
        {
            if (playerTransform == null) return;

            float playerY = playerTransform.position.y;
            float enemyY = transform.position.y;
            bool playerElevated = playerY > enemyY + 0.5f;

            Vector2 rayOrigin = new Vector2(transform.position.x + (spriteRenderer.flipX ? -0.5f : 0.5f), transform.position.y);
            Vector2 rayDirection = new Vector2(spriteRenderer.flipX ? -1 : 1, -1);
            RaycastHit2D hit = Physics2D.Raycast(rayOrigin, rayDirection, 1.0f, LayerMask.GetMask("Ground", "Platform"));

            bool obstacleDetected = hit.collider != null;
            bool onGround = IsGrounded;

            if ((obstacleDetected || playerElevated) && onGround)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                IsGrounded = false;
            }
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.4f) IsGrounded = true;
            }
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            IsGrounded = false;
        }
    }
}