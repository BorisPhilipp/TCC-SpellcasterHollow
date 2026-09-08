using System;

public static class InteractionEvents
{
    public static event Action OnInteractionPerformed;

    public static void RaiseInteractionPerformed()
    {
        OnInteractionPerformed?.Invoke();
    }
}