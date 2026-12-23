using UnityEngine;
using UnityEngine.UI;

namespace LanternHollow
{
    /// <summary>
    /// Manages 3-phase wave spawning with 15-second intermission rest periods
    /// and UI Canvas status announcements.
    /// </summary>
    public class WaveManager : MonoBehaviour
    {
        [SerializeField] private int currentWave = 1;
        public int CurrentWave { get => currentWave; set => currentWave = value; }

        [SerializeField] private float intermissionTimer = 15f;
        public float IntermissionTimer { get => intermissionTimer; set => intermissionTimer = value; }

        [SerializeField] private int activeEnemiesCount = 0;
        public int ActiveEnemiesCount { get => activeEnemiesCount; set => activeEnemiesCount = value; }

        [SerializeField] private bool isIntermissionActive = false;
        public bool IsIntermissionActive { get => isIntermissionActive; set => isIntermissionActive = value; }

        [SerializeField] private Text waveStatusText;
        [SerializeField] private Text intermissionTextPanel;

        [SerializeField] private GameObject enemyPrefab;
        [SerializeField] private Transform[] spawnPoints;

        private int enemiesToSpawnThisPhase;
        private int enemiesRemainingThisPhase;

        void Start()
        {
            // Initialize first phase
            CurrentWave = 1;
            ActiveEnemiesCount = 0;
            IsIntermissionActive = false;
            IntermissionTimer = 15f;

            // Ensure UI text is initially clear
            if (waveStatusText != null) waveStatusText.text = "";
            if (intermissionTextPanel != null) intermissionTextPanel.text = "";

            // Start Phase 1
            BeginPhase();
        }

        void Update()
        {
            // Handle intermission countdown
            if (IsIntermissionActive)
            {
                IntermissionTimer -= Time.deltaTime;
                if (intermissionTextPanel != null)
                {
                    intermissionTextPanel.text = $"Phase {CurrentWave} Cleared! Next wave in: {IntermissionTimer:F1}s";
                }

                if (IntermissionTimer <= 0f)
                {
                    FinishIntermission();
                }
            }
        }

        /// <summary>
        /// Begins the current phase by spawning enemies.
        /// </summary>
        public void BeginPhase()
        {
            IsIntermissionActive = false;
            intermissionTextPanel?.gameObject.SetActive(false);

            switch (CurrentWave)
            {
                case 1:
                    enemiesToSpawnThisPhase = 1;
                    break;
                case 2:
                    enemiesToSpawnThisPhase = 2;
                    break;
                case 3:
                    enemiesToSpawnThisPhase = 5;
                    break;
                default:
                    enemiesToSpawnThisPhase = 0;
                    break;
            }

            enemiesRemainingThisPhase = enemiesToSpawnThisPhase;
            SpawnEnemies();
            UpdateWaveStatusUI();
        }

        /// <summary>
        /// Spawns enemies at designated spawn positions.
        /// </summary>
        private void SpawnEnemies()
        {
            for (int i = 0; i < enemiesRemainingThisPhase; i++)
            {
                // Use spawn point if available, otherwise use default position
                Transform spawnPoint = null;
                if (spawnPoints != null && spawnPoints.Length > 0 && i < spawnPoints.Length)
                {
                    spawnPoint = spawnPoints[i];
                }
                // Fallback to default position if no spawn points assigned
                if (spawnPoint == null)
                {
                    spawnPoint = new GameObject("DefaultSpawn").transform;
                    spawnPoint.position = new Vector3(0f, 0f, 0f);
                }
                if (spawnPoint != null && enemyPrefab != null)
                {
                    Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
                }
            }
            ActiveEnemiesCount = enemiesRemainingThisPhase;
        }

        /// <summary>
        /// Called when an enemy is destroyed.
        /// </summary>
        public void EnemyDestroyed()
        {
            activeEnemiesCount--;
            ActiveEnemiesCount = activeEnemiesCount;

            if (activeEnemiesCount <= 0)
            {
                PhaseCleared();
            }
        }

        /// <summary>
        /// Handles phase completion logic.
        /// </summary>
        private void PhaseCleared()
        {
            CurrentWave++;

            if (CurrentWave <= 3)
            {
                // Display phase cleared message
                if (waveStatusText != null)
                {
                    waveStatusText.text = $"Phase {CurrentWave - 1} Cleared! Next wave in: 15s";
                }

                // Start intermission
                IsIntermissionActive = true;
                IntermissionTimer = 15f;
            }
            else
            {
                // Phase 3 cleared - Victory!
                if (waveStatusText != null)
                {
                    waveStatusText.text = "Victory! All Waves Defeated!";
                }

                IsIntermissionActive = false;
                intermissionTextPanel?.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// Finishes the intermission and triggers the next phase.
        /// </summary>
        private void FinishIntermission()
        {
            IsIntermissionActive = false;
            intermissionTextPanel?.gameObject.SetActive(false);

            BeginPhase();
        }

        /// <summary>
        /// Updates the wave status UI text.
        /// </summary>
        private void UpdateWaveStatusUI()
        {
            if (waveStatusText != null)
            {
                waveStatusText.text = $"Wave {CurrentWave}: Survive and defeat all enemies!";
            }
        }
    }
}