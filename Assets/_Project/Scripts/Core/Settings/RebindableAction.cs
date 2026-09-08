using UnityEngine.InputSystem;

public class RebindableAction
{
    public readonly string DisplayName;
    public readonly InputAction Action;
    public readonly int BindingIndex;

    public RebindableAction(string displayName, InputAction action, int bindingIndex)
    {
        DisplayName = displayName;
        Action = action;
        BindingIndex = bindingIndex;
    }
}