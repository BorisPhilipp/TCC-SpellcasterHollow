using UnityEngine;
using Project.Core.Loading;
using Project.UI.Global;

namespace Project.UI.Pause
{
    public class PauseController : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private GameObject pauseScreen;

        [Header("Jogador")]
        [SerializeField] private PlayerControlLock playerControlLock;

        [Header("Input")]
        [SerializeField] private InputHandler inputHandler;

        [Header("Cenas")]
        [SerializeField] private string mainMenuSceneName = "MainMenu";

        private bool isPaused = false;

        private void Start()
        {
            pauseScreen.SetActive(false);
        }

        private void OnEnable()
        {
            if (inputHandler != null)
            {
                inputHandler.OnPausePerformed += HandlePausePerformed;
            }
        }

        private void OnDisable()
        {
            if (inputHandler != null)
            {
                inputHandler.OnPausePerformed -= HandlePausePerformed;
            }
        }

        private void HandlePausePerformed()
        {
            if (isPaused) Resume();
            else Pause();
        }

        private void Pause()
        {
            pauseScreen.SetActive(true);
            Time.timeScale = 0f;
            isPaused = true;
            playerControlLock?.Lock();
        }

        private void Resume()
        {
            // As opções podem estar em um Canvas separado do menu de pausa.
            // Fechá-las explicitamente impede que Audio/Video permaneçam na tela ao sair com Esc.
            OptionsMenuController.Instance?.Close();
            pauseScreen.SetActive(false);
            Time.timeScale = 1f;
            isPaused = false;
            playerControlLock?.Unlock();
        }

        public void PauseToGame()
        {
            Resume();
        }

        public void OptionsButton()
        {
            OptionsMenuController.Instance?.Open();
        }

        public void QuitToMainMenuButton()
        {
            ConfirmationDialogController.Instance?.Show(
                "Deseja desistir mesmo, Feiticeiro?",
                onConfirm: GoToMainMenu
            );
        }

        private void GoToMainMenu()
        {
            Time.timeScale = 1f;
            isPaused = false;
            LoadingManager.Instance?.LoadScene(mainMenuSceneName);
        }

        public void ExitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
