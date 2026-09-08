using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class InputHandler : MonoBehaviour
{
    private GameInput inputHandler;

    private const string PREF_BINDINGS_KEY = "input_binding_overrides";

    // ... (todos os eventos/propriedades existentes permanecem idênticos) ...

    public event Action OnPausePerformed;
    public event Action OnInteractPerformed;
    public event Action OnJumpPerformed;
    public Vector2 MoveInput { get; private set; }
    public bool IsSprinting { get; private set; }
    public Vector2 LookInput { get; private set; }
    public event Action OnAttackStarted;
    public event Action OnAttackCanceled;
    public bool IsAttackHeld { get; private set; }
    public event Action<float> OnSpellScrollPerformed;
    public event Action<int> OnSpellSlotSelected;

    /// <summary>Expõe o asset gerado para o sistema de rebind, sem vazar o New Input System para outros consumidores de gameplay.</summary>
    public GameInput Actions => inputHandler;

    private void Awake()
    {
        inputHandler = new GameInput();
        LoadBindingOverrides();
    }

    private void LoadBindingOverrides()
    {
        string json = PlayerPrefs.GetString(PREF_BINDINGS_KEY, string.Empty);
        if (!string.IsNullOrEmpty(json))
        {
            inputHandler.asset.LoadBindingOverridesFromJson(json);
        }
    }

    /// <summary>Salva os rebinds atuais em PlayerPrefs. Chamado pelo KeybindingsController após cada rebind bem-sucedido ou reset.</summary>
    public void SaveBindingOverrides()
    {
        string json = inputHandler.asset.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString(PREF_BINDINGS_KEY, json);
    }
    private void OnEnable()
    {
        inputHandler.Player.Enable();

        inputHandler.Player.Jump.performed += HandleJumpPerformed;

        inputHandler.Player.Move.performed += HandleMovePerformed;
        inputHandler.Player.Move.canceled += HandleMoveCanceled;

        inputHandler.Player.Sprint.started += HandleSprintStarted;
        inputHandler.Player.Sprint.canceled += HandleSprintCanceled;

        inputHandler.Player.Look.performed += HandleLookPerformed;
        inputHandler.Player.Look.canceled += HandleLookCanceled;

        inputHandler.Player.Attack.started += HandleAttackStarted;
        inputHandler.Player.Attack.canceled += HandleAttackCanceled;

        inputHandler.Player.SpellScroll.performed += HandleSpellScrollPerformed;
        inputHandler.Player.SelectSpellSlot.performed += HandleSelectSpellSlotPerformed;
        
        inputHandler.Player.Interact.performed += HandleInteractPerformed;
        
        inputHandler.Player.Pause.performed += HandlePausePerformed;
    }

    private void OnDisable()
    {
        inputHandler.Player.Jump.performed -= HandleJumpPerformed;

        inputHandler.Player.Move.performed -= HandleMovePerformed;
        inputHandler.Player.Move.canceled -= HandleMoveCanceled;

        inputHandler.Player.Sprint.started -= HandleSprintStarted;
        inputHandler.Player.Sprint.canceled -= HandleSprintCanceled;

        inputHandler.Player.Look.performed -= HandleLookPerformed;
        inputHandler.Player.Look.canceled -= HandleLookCanceled;

        inputHandler.Player.Attack.started -= HandleAttackStarted;
        inputHandler.Player.Attack.canceled -= HandleAttackCanceled;

        inputHandler.Player.SpellScroll.performed -= HandleSpellScrollPerformed;
        inputHandler.Player.SelectSpellSlot.performed -= HandleSelectSpellSlotPerformed;
        
        inputHandler.Player.Interact.performed -= HandleInteractPerformed;
        
        inputHandler.Player.Pause.performed -= HandlePausePerformed;

        inputHandler.Player.Disable();
    }

    private void OnDestroy()
    {
        inputHandler?.Dispose();
    }

    private void HandleJumpPerformed(InputAction.CallbackContext ctx)
    {
        OnJumpPerformed?.Invoke();
    }

    private void HandleMovePerformed(InputAction.CallbackContext ctx)
    {
        MoveInput = ctx.ReadValue<Vector2>();
    }

    private void HandleMoveCanceled(InputAction.CallbackContext ctx)
    {
        MoveInput = Vector2.zero;
    }

    private void HandleSprintStarted(InputAction.CallbackContext ctx)
    {
        IsSprinting = true;
    }

    private void HandleSprintCanceled(InputAction.CallbackContext ctx)
    {
        IsSprinting = false;
    }

    private void HandleLookPerformed(InputAction.CallbackContext ctx)
    {
        LookInput = ctx.ReadValue<Vector2>();
    }

    private void HandleLookCanceled(InputAction.CallbackContext ctx)
    {
        LookInput = Vector2.zero;
    }

    private void HandleAttackStarted(InputAction.CallbackContext ctx)
    {
        IsAttackHeld = true;
        OnAttackStarted?.Invoke();
    }

    private void HandleAttackCanceled(InputAction.CallbackContext ctx)
    {
        IsAttackHeld = false;
        OnAttackCanceled?.Invoke();
    }

    private void HandleSpellScrollPerformed(InputAction.CallbackContext ctx)
    {
        float value = ctx.ReadValue<float>();
        OnSpellScrollPerformed?.Invoke(value);
    }

    private void HandleSelectSpellSlotPerformed(InputAction.CallbackContext ctx)
    {

        if (int.TryParse(ctx.control.name, out int number))
        {
            int index = number - 1;
            OnSpellSlotSelected?.Invoke(index);
        }
    }
    
    private void HandleInteractPerformed(InputAction.CallbackContext ctx)
    {
        OnInteractPerformed?.Invoke();
    }
    
    private void HandlePausePerformed(InputAction.CallbackContext ctx)
    {
        OnPausePerformed?.Invoke();
    }
}