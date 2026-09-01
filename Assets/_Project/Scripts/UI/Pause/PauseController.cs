using UnityEngine;
using Project.Core.Loading;
using Project.UI.Global;

namespace _Project.Scripts.UI.Pause
{
    /// <summary>
    /// Controla pausar/despausar o jogo e a navegação própria da tela de
    /// pausa: continuar, abrir opções globais, e sair para o menu principal
    /// (com confirmação global). Não possui mais painéis locais de
    /// Options/Confirmation - compartilhados com o MainMenuController via
    /// OptionsMenuController e ConfirmationDialogController.
    /// </summary>
    public class PauseController : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private GameObject pauseScreen;

        [Header("Scripts do jogador")]
        [SerializeField] private MouseLook mouseLook;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private PlayerSpellCaster playerSpellCaster;

        [Header("Cenas")]
        [SerializeField] private string mainMenuSceneName = "MainMenu";

        private bool isPaused = false;

        private void Start()
        {
            pauseScreen.SetActive(false);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (isPaused)
                {
                    Resume();
                }
                else
                {
                    Pause();
                }
            }
        }

        private void Pause()
        {
            pauseScreen.SetActive(true);
            Time.timeScale = 0f;
            isPaused = true;

            SetPlayerScriptsEnabled(false);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void Resume()
        {
            pauseScreen.SetActive(false);
            Time.timeScale = 1f;
            isPaused = false;

            SetPlayerScriptsEnabled(true);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void SetPlayerScriptsEnabled(bool state)
        {
            if (mouseLook != null)
            {
                mouseLook.enabled = state;
            }
            else
            {
                Debug.LogWarning("PauseController: referência de MouseLook não atribuída no Inspector.");
            }

            if (playerController != null)
            {
                playerController.enabled = state;
            }
            else
            {
                Debug.LogWarning("PauseController: referência de PlayerController não atribuída no Inspector.");
            }

            if (playerSpellCaster != null)
            {
                playerSpellCaster.enabled = state;
            }
            else
            {
                Debug.LogWarning("PauseController: referência de PlayerSpellCaster não atribuída no Inspector.");
            }
        }

        /// <summary>Ligado ao botão "Continuar" da tela de pausa.</summary>
        public void PauseToGame()
        {
            Resume();
            Debug.Log("Tela de CONTINUAR Selecionada");
        }

        /// <summary>Ligado ao botão "Configurações" da tela de pausa.</summary>
        public void OptionsButton()
        {
            if (OptionsMenuController.Instance == null)
            {
                Debug.LogError("[PauseController] OptionsMenuController não encontrado.");
                return;
            }

            Debug.Log("Abrindo Configurações");
            OptionsMenuController.Instance.Open();
        }

        /// <summary>Ligado ao botão "Sair para o Menu" da tela de pausa.</summary>
        public void QuitToMainMenuButton()
        {
            if (ConfirmationDialogController.Instance == null)
            {
                Debug.LogError("[PauseController] ConfirmationDialogController não encontrado.");
                return;
            }

            ConfirmationDialogController.Instance.Show(
                "Deseja desistir mesmo, feiticeiro?",
                onConfirm: GoToMainMenu
            );
        }

        private void GoToMainMenu()
        {
            if (LoadingManager.Instance == null)
            {
                Debug.LogError("[PauseController] LoadingManager não encontrado.");
                return;
            }

            // Garante que o jogo não continue pausado na próxima cena.
            Time.timeScale = 1f;
            isPaused = false;

            Debug.Log("Retornando para o Menu Principal");
            LoadingManager.Instance.LoadScene(mainMenuSceneName);
        }

        public void ExitGame()
        {
            Debug.Log("Saindo do jogo");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}