using System;
using UnityEngine;

public class TriggerDoor : MonoBehaviour, IInteractable
{
    private Animator _doorAnimator;

    // Controla se o jogador está dentro da área do Trigger
    private bool _playerInRange = false;

    // Controla o estado atual da porta
    private bool _isOpen = false;

    void Start()
    {
        _doorAnimator = GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == ("Player"))
        {
            _playerInRange = true;
            
            // _doorAnimator.SetTrigger("Open"); //caso lembre voltar a esse comportamento.
        }
    }

    private void OnTriggerExit(Collider other) //
    {
        if (other.tag == ("Player"))
        {
            _playerInRange = false;
            
            // _doorAnimator.SetTrigger("Closed"); //caso lembre voltar a esse comportamento.
        }
    }

    void Update()
    {
        // Só permite interagir com a porta se o jogador estiver dentro do Trigger
        if (_playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Interact();
        }
    }
    
    // Abre e Fecha da porta
    public void Interact()
    {
        _isOpen = !_isOpen;
        _doorAnimator.SetTrigger(_isOpen ? "Open" : "Closed");
    }
}