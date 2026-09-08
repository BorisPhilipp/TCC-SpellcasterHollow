using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

// Uma linha da lista de rebind: nome da ação + botão mostrando a tecla
// atual. Não decide QUAL ação está editando - recebe isso pronto via
// Setup(), chamado pelo KeybindingsController.
public class KeybindRow : MonoBehaviour
{
    [SerializeField] private TMP_Text actionNameText;
    [SerializeField] private Button rebindButton;
    [SerializeField] private TMP_Text keyText;

    private RebindableAction boundAction;
    private InputActionRebindingExtensions.RebindingOperation activeRebind;
    private System.Action<RebindableAction> onRebindRequested;
    public RebindableAction BoundAction => boundAction;

    public void Setup(RebindableAction action, System.Action<RebindableAction> onRebindRequested)
    {
        boundAction = action;
        this.onRebindRequested = onRebindRequested;

        if (actionNameText != null)
        {
            actionNameText.text = action.DisplayName;
        }

        RefreshKeyLabel();

        rebindButton.onClick.RemoveAllListeners();
        rebindButton.onClick.AddListener(() => onRebindRequested?.Invoke(boundAction));
    }

    public void RefreshKeyLabel()
    {
        if (keyText != null)
        {
            keyText.text = boundAction.Action.GetBindingDisplayString(boundAction.BindingIndex);
        }
    }

    public void ShowWaitingForInput()
    {
        if (keyText != null)
        {
            keyText.text = "...";
        }
    }
}