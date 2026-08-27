using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("UI")]
    public GameObject mainMenuScreen;
    public GameObject pauseScreen;
    public GameObject optionsScreen;
    public GameObject certainScreen;

    [Header("Scripts do jogador")]
    public MouseLook mouseLook;  // Main camera do player aqui
    public PlayerController playerController;  // Componente do Player
    public PlayerSpellCaster playerSpellCaster;  // Aqui tbm

    private bool isPaused = false;

    void Start()
    {
        mainMenuScreen.SetActive(false);
        pauseScreen.SetActive(false);
        optionsScreen.SetActive(false);
        certainScreen.SetActive(false);
    }

    void Update()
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

    private void Pause() // pausa movimento de tudo
    {
        pauseScreen.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

        SetPlayerScriptsEnabled(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Resume() // retorna movimento de tudo
    {
        pauseScreen.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;

        SetPlayerScriptsEnabled(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void SetPlayerScriptsEnabled(bool state) // Habilita ou desabilita os scripts do jogador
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

    public void MainMenuPlayButton()
    {
        Debug.Log("Tela de Play Selecionada");
        SceneManager.LoadScene("AmbTestes");
        mainMenuScreen.SetActive(false);
        pauseScreen.SetActive(false);
        optionsScreen.SetActive(false);
        certainScreen.SetActive(false);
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
        Debug.Log("Indo para tela de escolher");
        mainMenuScreen.SetActive(false);
        pauseScreen.SetActive(false);
        optionsScreen.SetActive(false);
        certainScreen.SetActive(true);
    }
    
    public void QuitToMainMenuButton()
    {
        Debug.Log("Retornando para tela de Menu");
        pauseScreen.SetActive(false);
        optionsScreen.SetActive(false);
        certainScreen.SetActive(false);
        SceneManager.LoadScene("MainMenu");
        mainMenuScreen.SetActive(true);
    }

    public void ExitGame()
    {
        Debug.Log("Saindo do jogo");
        Application.Quit();
    }
}