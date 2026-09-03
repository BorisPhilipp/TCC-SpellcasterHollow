using UnityEngine;
using UnityEngine.SceneManagement;
using Project.Core.Loading;
using Project.UI.Pause;

namespace Project.UI.GameOver
{
    public class GameOverController : MonoBehaviour
    {
        [Header("Jogador")]
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private PlayerControlLock playerControlLock;

        [Header("UI")]
        [SerializeField] private GameObject gameOverScreen;

        [Header("Sistemas")]
        [Tooltip("Desabilitado automaticamente ao morrer, para impedir que Esc abra o Pause sobre a tela de Game Over.")]
        [SerializeField] private PauseController pauseController;

        private void Start()
        {
            if (gameOverScreen != null)
            {
                gameOverScreen.SetActive(false);
            }

            if (playerHealth != null)
            {
                playerHealth.OnDeath += HandlePlayerDeath;
            }
            else
            {
                Debug.LogError("[GameOverController] PlayerHealth não atribuído.");
            }
        }

        private void OnDestroy()
        {
            if (playerHealth != null)
            {
                playerHealth.OnDeath -= HandlePlayerDeath;
            }
        }

        private void HandlePlayerDeath()
        {
            if (gameOverScreen != null)
            {
                gameOverScreen.SetActive(true);
            }

            playerControlLock?.Lock();
            Time.timeScale = 0f;

            if (pauseController != null)
            {
                pauseController.enabled = false;
            }
        }

        public void RestartLevel()
        {
            Time.timeScale = 1f;

            if (LoadingManager.Instance == null)
            {
                Debug.LogError("[GameOverController] LoadingManager não encontrado.");
                return;
            }

            string currentSceneName = SceneManager.GetActiveScene().name;
            LoadingManager.Instance.LoadScene(currentSceneName);
        }
    }
}