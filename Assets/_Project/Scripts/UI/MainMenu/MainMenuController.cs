using UnityEngine;
using Project.Core.Loading;
using Project.UI.Global;

namespace _Project.Scripts.UI.MainMenu
{
    /// <summary>
    /// Controla apenas a navegação própria da cena MainMenu: iniciar o
    /// jogo, abrir o menu de opções global e pedir confirmação de saída.
    /// Não possui mais painéis locais de Options/Confirmation - esses são
    /// serviços globais compartilhados com o PauseMenu (ver OptionsMenuController
    /// e ConfirmationDialogController).
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private GameObject mainMenuScreen;

        [Header("Cenas")]
        [SerializeField] private string gameplaySceneName = "AmbTestes";

        private void Start()
        {
            // Único painel local restante - garante que esteja visível
            // mesmo que tenha ficado desativado no Editor por engano.
            if (mainMenuScreen != null)
            {
                mainMenuScreen.SetActive(true);
            }
        }

        public void PlayButton()
        {
            if (LoadingManager.Instance == null)
            {
                Debug.LogError("[MainMenuController] LoadingManager não encontrado.");
                return;
            }

            Debug.Log("Jogo iniciando");
            LoadingManager.Instance.LoadScene(gameplaySceneName);
        }

        public void OptionsButton()
        {
            if (OptionsMenuController.Instance == null)
            {
                Debug.LogError("[MainMenuController] OptionsMenuController não encontrado.");
                return;
            }

            Debug.Log("Abrindo Configurações");
            OptionsMenuController.Instance.Open();
        }

        /// <summary>Ligado ao botão "Sair do Jogo" da tela principal.</summary>
        public void QuitToMenuButton()
        {
            if (ConfirmationDialogController.Instance == null)
            {
                Debug.LogError("[MainMenuController] ConfirmationDialogController não encontrado.");
                return;
            }

            ConfirmationDialogController.Instance.Show(
                "Tem certeza que deseja sair do jogo?",
                onConfirm: ExitGame
            );
        }

        private void ExitGame()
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