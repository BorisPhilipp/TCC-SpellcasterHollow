using UnityEngine;

// Centraliza travar/destravar os controles do jogador (movimento, mira,
// conjuração) e o estado do cursor. Usado tanto pelo PauseController
// quanto pela mecânica de morte, evitando duplicar a mesma lógica de
// habilitar/desabilitar scripts em mais de um lugar.
public class PlayerControlLock : MonoBehaviour
{
    private MouseLook mouseLook;
    private PlayerController playerController;
    private PlayerSpellCaster playerSpellCaster;

    private void Awake()
    {
        mouseLook = GetComponent<MouseLook>();
        playerController = GetComponent<PlayerController>();
        playerSpellCaster = GetComponent<PlayerSpellCaster>();
    }

    public void Lock()
    {
        SetScriptsEnabled(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Unlock()
    {
        SetScriptsEnabled(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void SetScriptsEnabled(bool state)
    {
        if (mouseLook != null) mouseLook.enabled = state;
        if (playerController != null) playerController.enabled = state;
        if (playerSpellCaster != null) playerSpellCaster.enabled = state;
    }
}