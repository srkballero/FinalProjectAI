using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
namespace LanternHollow
{
    /// <summary>
    /// Controls the Cyclops player with movement, jumping, dynamic sprite state, health/invulnerability, and Optic Blast shooting.
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float health = 5.0f;
        public float Health { get => health; set => health = value; }

        [SerializeField] private bool isInvulnerable = false;
        public bool IsInvulnerable { get => isInvulnerable; set => isInvulnerable = value; }

        [SerializeField] private float moveSpeed = 2.2f;
        public float MoveSpeed { get => moveSpeed; set => moveSpeed = value; }

        [SerializeField] private float jumpForce = 5.88f;
        public float JumpForce { get => jumpForce; set => jumpForce = value; }

        [SerializeField] private bool isGrounded = false;
        public bool IsGrounded { get => isGrounded; set => isGrounded = value; }

        [SerializeField] private float attackCooldown = 0.5f;
        public float AttackCooldown { get => attackCooldown; set => attackCooldown = value; }

        [SerializeField] private float laserSpeed = 10.0f;
        public float LaserSpeed { get => laserSpeed; set => laserSpeed = value; }

        [SerializeField] private Sprite idleSprite;
        [SerializeField] private Sprite walkSprite;
        [SerializeField] private Sprite jumpSprite;
        [SerializeField] private Sprite attackSprite;
        [SerializeField] private Sprite hitSprite;

        [SerializeField] private GameObject opticBlastPrefab;

        private SpriteRenderer spriteRenderer;
        private Rigidbody2D rb;
        private float invulnerabilityDuration = 1.0f;
        private float invulnerabilityTimer = 0f;
        private bool _isAttacking = false;
        private float attackTimer = 0f;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody2D>();
            }
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

private void Start()
{
    if (spriteRenderer == null)
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
}


        private void Update()
        {
            // Invulnerability timer decay
            if (isInvulnerable)
            {
                invulnerabilityTimer -= Time.deltaTime;
                if (invulnerabilityTimer <= 0f)
                {
                    isInvulnerable = false;
                    if (spriteRenderer != null)
                    {
                        Color c = spriteRenderer.color;
                        c.a = 1.0f;
                        spriteRenderer.color = c;
                    }
                }
            }

                        // Attack input - J key (Input System + Legacy)
            bool attackPressed = (Keyboard.current != null && Keyboard.current.jKey.wasPressedThisFrame) || Input.GetKeyDown(KeyCode.J);

            if (attackPressed && !_isAttacking)
            {
                _isAttacking = true;
                attackTimer = attackCooldown;
                FireOpticBlast();
            }
// Auto-reset attack cooldown
            if (_isAttacking)
            {
                attackTimer -= Time.deltaTime;
                if (attackTimer <= 0f)
                {
                    _isAttacking = false;
                }
            }
// Auto-reset attack cooldown
            // Horizontal movement with A/D keys
            float moveInput = 0f;
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.aKey.isPressed)
                {
                    moveInput = -1f;
                }
                else if (keyboard.dKey.isPressed)
                {
                    moveInput = 1f;
                }
            }

            
            // Sprite flipping based on movement direction
            if (spriteRenderer != null)
            {
                if (moveInput < 0)
                {
                    spriteRenderer.flipX = true;
                }
                else if (moveInput > 0)
                {
                    spriteRenderer.flipX = false;
                }
                // If moveInput == 0, maintain current facing direction
            }// Move the player
            rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

            // Jump with Space or W key
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W))
            {
                if (isGrounded)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                    isGrounded = false;
                }
            }

            // Update sprite state
            UpdateSpriteState();
        }

        private void UpdateSpriteState()
        {
            // Determine current sprite based on game state
            if (rb == null) return;

            float velocityX = Mathf.Abs(rb.linearVelocity.x);

            // Attacking state takes priority
            if (_isAttacking)
            {
                if (spriteRenderer != null && attackSprite != null)
                {
                    spriteRenderer.sprite = attackSprite;
                }
                return;
            }

            // Air / Jump state
            if (!IsGrounded)
            {
                if (spriteRenderer != null && jumpSprite != null)
                {
                    spriteRenderer.sprite = jumpSprite;
                }
                return;
            }

            // Ground state - check movement
            if (velocityX > 0.01f)
            {
                // Moving ground
                if (spriteRenderer != null && walkSprite != null)
                {
                    spriteRenderer.sprite = walkSprite;
                }
            }
            else
            {
                // Idle ground
                if (spriteRenderer != null && idleSprite != null)
                {
                    spriteRenderer.sprite = idleSprite;
                }
            }
        }

        private void FireOpticBlast()
        {
            if (opticBlastPrefab == null) return;

            // Visor offset, inverted based on facing direction
            Vector3 spawnPosition = transform.position + new Vector3(0.4f, 0.3f, 0f);
            if (spriteRenderer != null && spriteRenderer.flipX)
            {
                spawnPosition.x -= 0.4f; // invert offset for left-facing
            }

            // Instantiate the projectile
            GameObject blast = Instantiate(opticBlastPrefab, spawnPosition, Quaternion.identity);

            // Set direction based on facing direction
            OpticBlast blastScript = blast.GetComponent<OpticBlast>();
            if (blastScript != null)
            {
                int direction = spriteRenderer.flipX ? -1 : 1;
                blastScript.SetDirection(direction);
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            // Detect contact with Enemy - reduce health when not invulnerable
            if (!isInvulnerable && collision.gameObject.CompareTag("Enemy"))
            {
                Health -= 1.0f;
                // Game Over check
                if (Health <= 0f)
                {
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                }
                isInvulnerable = true;
                invulnerabilityTimer = invulnerabilityDuration;

                // Flash sprite renderer for visual damage feedback
                if (spriteRenderer != null)
                {
                    Color c = spriteRenderer.color;
                    c.a = 0.5f;
                    spriteRenderer.color = c;
                }
            }
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            // Ground contact check - retain existing logic using contacts array
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.4f)
                {
                    isGrounded = true;
                    return;
                }
            }
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            // Check if we're exiting all ground contacts
            bool stillOnGround = false;
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.4f)
                {
                    stillOnGround = true;
                    break;
                }
            }
            if (!stillOnGround)
            {
                isGrounded = false;
            }
        }
    }
}