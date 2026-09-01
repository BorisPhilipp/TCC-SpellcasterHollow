using UnityEngine;
using Project.Core.Loading;

public class PauseMenu : MonoBehaviour
{
    [Header("UI")]
    public GameObject mainMenuScreen;
    public GameObject pauseScreen;
    public GameObject optionsScreen;
    public GameObject certainScreen;

    [Header("Scripts do jogador")]
    public MouseLook mouseLook;
    public PlayerController playerController;
    public PlayerSpellCaster playerSpellCaster;

    [Header("Cenas")]
    [SerializeField] private string gameplaySceneName = "Debug_0Level";
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private bool isPaused = false;

    private void Start()
    {
        mainMenuScreen.SetActive(false);
        pauseScreen.SetActive(false);
        optionsScreen.SetActive(false);
        certainScreen.SetActive(false);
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
            Debug.LogWarning("PauseMenu: referência de MouseLook não atribuída no Inspector.");
        }

        if (playerController != null)
        {
            playerController.enabled = state;
        }
        else
        {
            Debug.LogWarning("PauseMenu: referência de PlayerController não atribuída no Inspector.");
        }

        if (playerSpellCaster != null)
        {
            playerSpellCaster.enabled = state;
        }
        else
        {
            Debug.LogWarning("PauseMenu: referência de PlayerSpellCaster não atribuída no Inspector.");
        }
    }

    /// <summary>
    /// Prepara a cena atual antes de qualquer troca de cena: garante que o
    /// tempo volte ao normal e o cursor fique num estado neutro. Chamado
    /// antes de qualquer LoadingManager.LoadScene disparado por este menu.
    /// </summary>
    private void PrepareForSceneTransition()
    {
        Time.timeScale = 1f;
        isPaused = false;
    }

    public void MainMenuPlayButton()
    {
        if (LoadingManager.Instance == null)
        {
            Debug.LogError("[PauseMenu] LoadingManager não encontrado.");
            return;
        }

        Debug.Log("Tela de Play Selecionada");
        PrepareForSceneTransition();
        LoadingManager.Instance.LoadScene(gameplaySceneName);
    }

    public void PauseToGame()
    {
        Resume();
        Debug.Log("Tela de CONTINUAR Selecionada");
    }

    public void BackToPauseScreen()
    {
        Debug.Log("Voltando para tela de Pause");
        mainMenuScreen.SetActive(false);
        pauseScreen.SetActive(true);
        optionsScreen.SetActive(false);
        certainScreen.SetActive(false);
    }

    public void OptionsButton()
    {
        Debug.Log("Tela de Config Selecionada");
        mainMenuScreen.SetActive(false);
        pauseScreen.SetActive(false);
        optionsScreen.SetActive(true);
        certainScreen.SetActive(false);
    }

    public void QuitToMenuButton()
    {
        Debug.Log("Indo para tela de confirmação de saída");
        mainMenuScreen.SetActive(false);
        pauseScreen.SetActive(false);
        optionsScreen.SetActive(false);
        certainScreen.SetActive(true);
    }

    public void QuitToMainMenuButton()
    {
        if (LoadingManager.Instance == null)
        {
            Debug.LogError("[PauseMenu] LoadingManager não encontrado.");
            return;
        }

        Debug.Log("Retornando para tela de Menu");
        PrepareForSceneTransition();

        pauseScreen.SetActive(false);
        optionsScreen.SetActive(false);
        certainScreen.SetActive(false);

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