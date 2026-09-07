using System;

// Canal de evento leve e desacoplado, usado para sinalizar que uma
// interação (IInteractable) foi efetivamente realizada — independente
// de qual objeto do mundo a originou. Consumido por sistemas puramente
// visuais/sonoros (ex: animação da mão) que precisam reagir a qualquer
// interação sem conhecer cada implementação individualmente.
// Não guarda estado nem referência de instância: é só um ponto de
// notificação, não um Singleton de comportamento.
public static class InteractionEvents
{
    public static event Action OnInteractionPerformed;

    public static void RaiseInteractionPerformed()
    {
        OnInteractionPerformed?.Invoke();
    }
}