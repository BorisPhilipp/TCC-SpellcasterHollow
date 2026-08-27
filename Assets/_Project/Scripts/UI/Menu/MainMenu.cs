using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("UI")]
    public GameObject mainMenuScreen;
    public GameObject optionsScreen;
    public GameObject certainScreen;

    [Header("Scripts do jogador")]
    public MouseLook mouseLook;  // Main camera do player aqui
    public PlayerController playerController;  // Componente do Player
    public PlayerSpellCaster playerSpellCaster;  // Aqui tbm
    
    void Start()
    {
        mainMenuScreen.SetActive(true);
        optionsScreen.SetActive(false);
        certainScreen.SetActive(false);
    }
    
    public void GoToMainMenu()
    {
        Debug.Log("Retornando para o Menu");
        SceneManager.LoadScene("MainMenu");
    }
    
    public void PlayButton()
    {
        Debug.Log("Jogo iniciando");
        SceneManager.LoadScene("AmbTestes");
        mainMenuScreen.SetActive(false);
        optionsScreen.SetActive(false);
        certainScreen.SetActive(false);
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
        Debug.Log("Indo para tela de escolher");
        mainMenuScreen.SetActive(false);
        optionsScreen.SetActive(false);
        certainScreen.SetActive(true);
    }
    
    public void ExitGame()
    {
        Debug.Log("Saindo do jogo");
        Application.Quit();
    }
    
    public void BackToMenuScreen()
    {
        Debug.Log("Voltando para tela anterior");
        mainMenuScreen.SetActive(true);
        optionsScreen.SetActive(false);
        certainScreen.SetActive(false);
    }
    
}