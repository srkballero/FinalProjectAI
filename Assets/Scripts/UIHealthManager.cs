namespace LanternHollow
{
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>
    /// Manages the HUD health display for Cyclops, tracking heart icons
    /// based on the player's current health.
    /// </summary>
    public class UIHealthManager : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 3;
        public int MaxHealth
        {
            get => maxHealth;
            set => maxHealth = value;
        }

        [SerializeField] private int currentHealth;
        public int CurrentHealth
        {
            get => currentHealth;
            set => currentHealth = value;
        }

        [SerializeField] private RectTransform portraitFrame;
        [SerializeField] private Image portraitImage;
        [SerializeField] private Image[] heartImages;

        [SerializeField] private GameObject playerController;

        private LanternHollow.PlayerController pc;

        private void Awake()
        {
            // Find the PlayerController reference if not assigned
            if (playerController != null)
            {
                pc = playerController.GetComponent<LanternHollow.PlayerController>();
            }
            else
            {
                // Try to find Cyclops GameObject
                var cyclops = GameObject.Find("Cyclops");
                if (cyclops != null)
                {
                    pc = cyclops.GetComponent<LanternHollow.PlayerController>();
                }
            }

            // Initialize heart images state
            InitializeHearts();
        }

        private void Start()
        {
            // Subscribe to health changes if player controller found
            if (pc != null)
            {
                // Health is a property on PlayerController
            }
        }

        private void Update()
        {
            // Poll health status each frame
            if (pc != null)
            {
                UpdateHealthDisplay();
            }
        }

        private void UpdateHealthDisplay()
        {
            if (pc != null)
            {
                // Get current health as integer (clamp to max)
                int current = Mathf.Clamp((int)pc.Health, 0, maxHealth);
                this.currentHealth = current;

                // Enable/disable heart images based on health
                for (int i = 0; i < heartImages.Length; i++)
                {
                    // Heart i is active if we have at least i+1 health units
                    heartImages[i].enabled = (i < current);
                }
            }
        }

        private void InitializeHearts()
        {
            // Ensure all hearts are initially active (for 3 max health)
            for (int i = 0; i < heartImages.Length; i++)
            {
                heartImages[i].enabled = (i < maxHealth);
            }
        }
    }
}