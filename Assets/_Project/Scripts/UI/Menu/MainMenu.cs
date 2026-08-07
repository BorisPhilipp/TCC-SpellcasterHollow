using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    [Header("UI - Menu Principal")]
    public GameObject MenuScreenMain;
    public GameObject OptionsScreenMain;
    void Start()
    {
        MenuScreenMain.SetActive(false);
        OptionsScreenMain.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MenuPlayButton()
    {
        Debug.Log("Iniciar Jogo clicado");
        MenuScreenMain.SetActive(false);
        OptionsScreenMain.SetActive(false);
    }
    public void MenuOptionsButton()
    {
        Debug.Log("Configurações clicado");
        MenuScreenMain.SetActive(false);
    }

    public void MenuQuitButton()
    {
        Debug.Log("Quitar clicado");
        Application.Quit();
    }
}
