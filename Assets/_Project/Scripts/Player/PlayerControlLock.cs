using UnityEngine;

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