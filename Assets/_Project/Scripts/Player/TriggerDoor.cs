using UnityEngine;

public class TriggerDoor : MonoBehaviour, IInteractable
{
    private Animator _doorAnimator;

    // Controla o estado atual da porta
    private bool _isOpen = false;

    // Referência ao InputHandler do jogador, obtida uma única vez quando
    // ele entra no trigger (não usa Find nem GetComponent por frame).
    // Null enquanto nenhum jogador estiver na área.
    private InputHandler _playerInputHandler;

    void Start()
    {
        _doorAnimator = GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        InputHandler handler = other.transform.root.GetComponentInChildren<InputHandler>();
        if (handler == null) return;
        
        if (_playerInputHandler == handler) return;

        UnsubscribeFromInput();
        _playerInputHandler = handler;
        _playerInputHandler.OnInteractPerformed += Interact;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        UnsubscribeFromInput();
    }

    private void OnDisable()
    {
        // Segurança: se a porta for desativada/destruída enquanto o
        // jogador ainda estiver dentro do trigger, evita inscrição órfã.
        UnsubscribeFromInput();
    }

    private void UnsubscribeFromInput()
    {
        if (_playerInputHandler != null)
        {
            _playerInputHandler.OnInteractPerformed -= Interact;
            _playerInputHandler = null;
        }
    }

    // Abre e Fecha da porta
    public void Interact()
    {
        _isOpen = !_isOpen;
        _doorAnimator.SetTrigger(_isOpen ? "Open" : "Closed");
        InteractionEvents.RaiseInteractionPerformed();
    }
}