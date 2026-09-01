using UnityEngine;
using Project.Core.Loading;

public class MainMenu : MonoBehaviour
{
    [Header("UI")]
    public GameObject mainMenuScreen;
    public GameObject optionsScreen;
    public GameObject certainScreen; // tela de confirmação de saída

    [Header("Cenas")]
    [SerializeField] private string gameplaySceneName = "AmbTestes";

    private void Start()
    {
        mainMenuScreen.SetActive(true);
        optionsScreen.SetActive(false);
        certainScreen.SetActive(false);
    }

    public void PlayButton()
    {
        if (LoadingManager.Instance == null)
        {
            Debug.LogError("[MainMenu] LoadingManager não encontrado.");
            return;
        }

        Debug.Log("Jogo iniciando");
        LoadingManager.Instance.LoadScene(gameplaySceneName);
        // Não é necessário esconder os painéis manualmente: a tela de
        // loading (com fade) já cobre a tela antes da troca de cena,
        // e a cena MainMenu inteira será substituída em seguida.
    }

    public void GoToMainMenu()
    {
        if (LoadingManager.Instance == null)
        {
            Debug.LogError("[MainMenu] LoadingManager não encontrado.");
            return;
        }

        Debug.Log("Retornando para o Menu");
        LoadingManager.Instance.LoadScene("MainMenu");
    }

    public void OptionsButton()
    {
        Debug.Log("Tela de Config Selecionada");
        mainMenuScreen.SetActive(false);
        optionsScreen.SetActive(true);
        certainScreen.SetActive(false);
    }

    public void QuitToMenuButton()
    {
        Debug.Log("Indo para tela de confirmação de saída");
        mainMenuScreen.SetActive(false);
        optionsScreen.SetActive(false);
        certainScreen.SetActive(true);
    }

    public void BackToMenuScreen()
    {
        Debug.Log("Voltando para tela anterior");
        mainMenuScreen.SetActive(true);
        optionsScreen.SetActive(false);
        certainScreen.SetActive(false);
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