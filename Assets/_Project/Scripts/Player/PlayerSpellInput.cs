using UnityEngine;

public class PlayerSpellInput : MonoBehaviour
{
    public SpellCaster spellCaster;
    public SpellData[] availableSpells; // Array de ScriptableObjects SpellData

    private int currentSpellIndex = 0;

    void Start()
    {
        if (spellCaster == null)
        {
            spellCaster = GetComponent<SpellCaster>();
            if (spellCaster == null)
            {
                Debug.LogError("Componente 'SpellCaster' naão encontrado em PlayerSpellInput ou no GameObject.");
                enabled = false;
                return;
            }
        }

        if (availableSpells == null || availableSpells.Length == 0)
        {
            Debug.LogWarning("ATENÇÃO!! NENHUM FEITIÇO FOI ATRELADO NO PLAYERSPELLINPUT. ADICIONE NO INSPECTOR.");
        }
    }

    void Update()
    {
        // Input para selecionar feitiços (teclas numéricas bruh)
        for (int i = 0; i < availableSpells.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                SelectSpell(i);
                break;
            }
        }

        // Input para usar o feitiço selecionado (botão esquerdo do mouse)
        if (Input.GetButtonDown("Fire1") && availableSpells.Length > 0)
        {
            CastCurrentSpell();
        }
    }

    void SelectSpell(int index)
    {
        if (index >= 0 && index < availableSpells.Length)
        {
            currentSpellIndex = index;
            Debug.Log("Selected spell: " + availableSpells[currentSpellIndex].spellName);
            // Futuramente, atualizar HUD para mostrar feitiço selecionado
        }
    }

    void CastCurrentSpell()
    {
        if (availableSpells.Length > 0 && currentSpellIndex < availableSpells.Length)
        {
            spellCaster.CastSpell(availableSpells[currentSpellIndex]);
        }
    }
}
