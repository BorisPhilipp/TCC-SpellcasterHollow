using UnityEngine;
using UnityEngine.SceneManagement;
using Project.Core.Loading;

namespace Project.UI.GameOver
{
    /// <summary>
    /// Reage à morte do jogador: trava os controles, exibe a tela de Game
    /// Over e permite reiniciar a fase inteira. Fica na cena de gameplay
    /// (não é global) - cada fase tem a sua própria instância.
    /// </summary>
    public class GameOverController : MonoBehaviour
    {
        [Header("Jogador")]
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private PlayerControlLock playerControlLock;

        [Header("UI")]
        [SerializeField] private GameObject gameOverScreen;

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
        }

        /// <summary>Ligado ao botão "Tentar Novamente" da tela de Game Over.</summary>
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