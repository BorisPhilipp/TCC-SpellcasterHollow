using UnityEngine;
using Project.Core.Loading;
using Project.UI.Global;
// gerenciador do Menu Principal
namespace _Project.Scripts.UI.MainMenu
{

    public class MainMenuController : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private GameObject mainMenuScreen;

        [Header("Cenas")]
        [SerializeField] private string gameplaySceneName = "AmbTestes";

        private void Start()
        {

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