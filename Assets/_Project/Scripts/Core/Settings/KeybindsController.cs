using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Linq;

// Monta a lista de ações rebindáveis, inicia/cancela operações de rebind,
// e persiste o resultado via InputHandler. Não conhece detalhes visuais -
// isso é responsabilidade de KeybindRow.
public class KeybindingsController : MonoBehaviour
{
    [SerializeField] private InputHandler inputHandler;
    [SerializeField] private Transform rowsContainer;
    [SerializeField] private GameObject keybindRowPrefab;

    private readonly List<KeybindRow> rows = new List<KeybindRow>();
    private InputActionRebindingExtensions.RebindingOperation activeRebindOperation;

    private void Start()
    {
        if (inputHandler == null)
        {
            inputHandler = FindFirstObjectByType<InputHandler>();
        }

        if (inputHandler == null)
        {
            Debug.LogError($"[KeybindingsController] InputHandler não encontrado na cena atual.");
            return;
        }
        BuildRows();
    }

    private void BuildRows()
    {
        if (inputHandler == null || inputHandler.Actions == null) return;

        var actions = inputHandler.Actions.Player;

        var rebindableActions = new List<RebindableAction>
        {
            new RebindableAction("Andar para Frente", actions.Move, FindCompositePartIndex(actions.Move, "Up")),
            new RebindableAction("Andar para Trás", actions.Move, FindCompositePartIndex(actions.Move, "Down")),
            new RebindableAction("Andar para a Esquerda", actions.Move, FindCompositePartIndex(actions.Move, "Left")),
            new RebindableAction("Andar para a Direita", actions.Move, FindCompositePartIndex(actions.Move, "Right")),
            new RebindableAction("Correr", actions.Sprint, FindKeyboardBindingIndex(actions.Sprint)),
            new RebindableAction("Atirar", actions.Attack, FindMouseBindingIndex(actions.Attack)),
            new RebindableAction("Interagir", actions.Interact, FindKeyboardBindingIndex(actions.Interact)),
            new RebindableAction("Pular", actions.Jump, FindKeyboardBindingIndex(actions.Jump)),
            new RebindableAction("Pausar", actions.Pause, FindKeyboardBindingIndex(actions.Pause)),
            new RebindableAction("Feitiço 1", actions.SelectSpellSlot, FindNthBindingIndex(actions.SelectSpellSlot, 0)),
            new RebindableAction("Feitiço 2", actions.SelectSpellSlot, FindNthBindingIndex(actions.SelectSpellSlot, 1)),
            new RebindableAction("Feitiço 3", actions.SelectSpellSlot, FindNthBindingIndex(actions.SelectSpellSlot, 2)),
            new RebindableAction("Feitiço 4", actions.SelectSpellSlot, FindNthBindingIndex(actions.SelectSpellSlot, 3)),
            new RebindableAction("Feitiço 5", actions.SelectSpellSlot, FindNthBindingIndex(actions.SelectSpellSlot, 4)),
            new RebindableAction("Feitiço 6", actions.SelectSpellSlot, FindNthBindingIndex(actions.SelectSpellSlot, 5)),
        };

        foreach (var rebindable in rebindableActions)
        {
            if (rebindable.BindingIndex < 0)
            {
                Debug.LogWarning($"[KeybindingsController] Binding não encontrado para '{rebindable.DisplayName}'.");
                continue;
            }

            GameObject rowObj = Instantiate(keybindRowPrefab, rowsContainer);
            KeybindRow row = rowObj.GetComponent<KeybindRow>();
            row.Setup(rebindable, StartRebind);
            rows.Add(row);
        }
    }

    // Encontra o índice do binding de uma parte específica do composite
    // Move (Up/Down/Left/Right), pegando a PRIMEIRA ocorrência de teclado
    // dessa parte (a tecla principal WASD) - a segunda ocorrência (seta
    // direcional) permanece fixa como atalho alternativo, sem aparecer aqui.
    private int FindCompositePartIndex(InputAction action, string partName)
    {
        var bindings = action.bindings;
        for (int i = 0; i < bindings.Count; i++)
        {
            if (bindings[i].isPartOfComposite &&
                bindings[i].name.Equals(partName, System.StringComparison.OrdinalIgnoreCase) &&
                bindings[i].effectivePath.Contains("Keyboard"))
            {
                return i;
            }
        }
        return -1;
    }

    // Encontra o primeiro binding de teclado de uma ação simples.
    private int FindKeyboardBindingIndex(InputAction action)
    {
        var bindings = action.bindings;
        for (int i = 0; i < bindings.Count; i++)
        {
            if (!bindings[i].isComposite && !bindings[i].isPartOfComposite &&
                bindings[i].effectivePath.Contains("Keyboard"))
            {
                return i;
            }
        }
        return -1;
    }

    // Encontra o primeiro binding de mouse de uma ação simples (usado por Atirar).
    private int FindMouseBindingIndex(InputAction action)
    {
        var bindings = action.bindings;
        for (int i = 0; i < bindings.Count; i++)
        {
            if (!bindings[i].isComposite && !bindings[i].isPartOfComposite &&
                bindings[i].effectivePath.Contains("Mouse"))
            {
                return i;
            }
        }
        return -1;
    }

    // Encontra o índice do N-ésimo binding de teclado de uma ação com
    // múltiplos bindings simples (não composite) - usado por SelectSpellSlot,
    // onde cada tecla 1-6 é um binding separado, não partes de um composite.
    private int FindNthBindingIndex(InputAction action, int n)
    {
        var keyboardIndices = new List<int>();
        var bindings = action.bindings;

        for (int i = 0; i < bindings.Count; i++)
        {
            if (!bindings[i].isComposite && !bindings[i].isPartOfComposite &&
                bindings[i].effectivePath.Contains("Keyboard"))
            {
                keyboardIndices.Add(i);
            }
        }

        return n < keyboardIndices.Count ? keyboardIndices[n] : -1;
    }

    private void StartRebind(RebindableAction target)
    {
        if (activeRebindOperation != null) return;

        KeybindRow clickedRow = rows.Find(r => ReferenceEquals(r.BoundAction, target));
        clickedRow?.ShowWaitingForInput();

        target.Action.Disable();

        activeRebindOperation = target.Action.PerformInteractiveRebinding(target.BindingIndex)
            .WithControlsExcluding("Mouse/position")
            .WithControlsExcluding("Mouse/delta")
            .OnMatchWaitForAnother(0.1f)
            .OnComplete(operation => FinishRebind(target))
            .OnCancel(operation => CancelRebind(target))
            .Start();
    }

    private void FinishRebind(RebindableAction target)
    {
        activeRebindOperation?.Dispose();
        activeRebindOperation = null;
        target.Action.Enable();

        inputHandler.SaveBindingOverrides();
        RefreshAllRows();
    }

    private void CancelRebind(RebindableAction target)
    {
        activeRebindOperation?.Dispose();
        activeRebindOperation = null;
        target.Action.Enable();

        RefreshAllRows();
    }

    private void RefreshAllRows()
    {
        foreach (var row in rows)
        {
            row.RefreshKeyLabel();
        }
    }

    /// <summary>Restaura todos os bindings ao padrão original. Ligado ao botão "Restaurar Padrões".</summary>
    public void ResetToDefaults()
    {
        foreach (var actionMap in inputHandler.Actions.asset.actionMaps)
        {
            actionMap.RemoveAllBindingOverrides();
        }

        inputHandler.SaveBindingOverrides();
        RefreshAllRows();
    }
}