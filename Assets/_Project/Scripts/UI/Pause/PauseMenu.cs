using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("UI - Pausado")]
    public GameObject container;

    [Header("Scripts do jogador")]
    public MouseLook mouseLook;  // Main camera do player aqui
    public PlayerController playerController;  // Componente do Player
    public PlayerSpellCaster playerSpellCaster;  // Aqui tbm

    private bool isPaused = false;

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

    private void Pause()
    {
        container.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

        SetPlayerScriptsEnabled(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Resume()
    {
        container.SetActive(false);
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

    public void PlayButton()
    {
        Debug.Log("Tela de Play Selecionada");
        SceneManager.LoadScene("AmbTestes");
    }
    
    public void ContinueButton()
    {
        Resume();
        Debug.Log("Tela de CONTINUAR Selecionada");
    }

    public void OptionsButton()
    {
        Debug.Log("Tela de Config Selecionada");
        Resume();
    }

    public void QuitToMenuButton()
    {
        Debug.Log("Indo para o Menu Principal");
        SceneManager.LoadScene("MainMenu");
    }
    
    public void QuitButton()
    {
        Resume();
        Debug.Log("SAIR DA TELA");
    }
}