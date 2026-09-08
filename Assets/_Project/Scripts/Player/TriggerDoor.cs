using UnityEngine;

public class TriggerDoor : MonoBehaviour, IInteractable
{
    private Animator _doorAnimator;
    
    private bool _isOpen = false;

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
    
    public void Interact()
    {
        _isOpen = !_isOpen;
        _doorAnimator.SetTrigger(_isOpen ? "Open" : "Closed");
        InteractionEvents.RaiseInteractionPerformed();
    }
}