using UnityEngine;
using System.Collections.Generic;

// Gerencia o sistema de conjuração de feitiços do jogador.
// Controla mana, seleção de feitiços e execução de habilidades.
public class PlayerSpellCaster : MonoBehaviour
{
    [Header("Sistema de Mana")]
    public float maxMana = 100f;
    public float currentMana = 100f;
    public float manaRegenRate = 5f; // mana por segundo

    [Header("Feitiços Disponíveis")]
    public List<Spell> availableSpells = new List<Spell>();
    private int currentSpellIndex = 0;

    [Header("Referências")]
    public Camera playerCamera;
    public Transform spellCastPoint; // ponto de onde os feitiços são lançados

    [Header("UI")]
    public SpellUI spellUI; // referência para a UI dos feitiços

    [Header("Áudio")]
    public AudioClip notEnoughManaSound; // tocado quando falta mana para conjurar
    public AudioClip spellSwitchSound;   // tocado ao trocar de feitiço

    private void Start()
    {
        foreach (Spell spell in availableSpells)
        {
            if (spell != null)
            {
                spell.Initialize(this, playerCamera);
            }
        }

        currentMana = maxMana;

        if (spellUI != null)
        {
            spellUI.Initialize(this);
            spellUI.UpdateManaBar(currentMana, maxMana);
            spellUI.UpdateSpellList(availableSpells);   // NOVO: popula a lista de slots

            if (availableSpells.Count > 0)
            {
                spellUI.UpdateCurrentSpell(availableSpells[currentSpellIndex]);
                spellUI.HighlightSlot(currentSpellIndex);   // NOVO: destaca o slot inicial
            }
        }
    }

    private void Update()
    {
        HandleSpellCasting();
        HandleSpellSwitching();
        UpdateSpellCooldowns();
        RegenerateMana();
    }
    
    // Gerencia a conjuração de feitiços
    private void HandleSpellCasting()
    {
        // Conjurar feitiço atual (botão esquerdo do mouse ou Fire1)
        if (Input.GetButtonDown("Fire1"))
        {
            CastCurrentSpell();
        }
    }
    
    // Gerencia a troca entre feitiços
    private void HandleSpellSwitching()
    {
        if (availableSpells.Count <= 1) return;

        // Troca com scroll do mouse
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f)
        {
            SwitchToNextSpell();
        }
        else if (scroll < 0f)
        {
            SwitchToPreviousSpell();
        }

        // Troca direta com teclas numéricas (1-9)
        for (int i = 0; i < Mathf.Min(9, availableSpells.Count); i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                SwitchToSpell(i);
            }
        }
    }

    // Conjura o feitiço atual
    public void CastCurrentSpell()
    {
        if (availableSpells.Count == 0) return;

        Spell currentSpell = availableSpells[currentSpellIndex];
        if (currentSpell == null) return;

        if (currentSpell.CanCast())
        {
            currentSpell.Cast();
        }
        else
        {
            // Feedback de que não pode conjurar (pouca mana ou em cooldown)
            if (currentMana < currentSpell.manaCost)
            {
                Debug.Log("Mana insuficiente!");
                AudioManager.Instance?.PlayUISound(notEnoughManaSound);

                if (spellUI != null)
                {
                    spellUI.ShowNotEnoughMana();
                }
            }
            // Se não é falta de mana, a causa é cooldown — sem feedback sonoro/visual específico por enquanto
        }
    }
    
    // Troca para o próximo feitiço
    public void SwitchToNextSpell()
    {
        currentSpellIndex = (currentSpellIndex + 1) % availableSpells.Count;
        UpdateCurrentSpellUI();
    }
    
    // Troca para o feitiço anterior
    public void SwitchToPreviousSpell()
    {
        currentSpellIndex--;
        if (currentSpellIndex < 0)
        {
            currentSpellIndex = availableSpells.Count - 1;
        }
        UpdateCurrentSpellUI();
    }
    
    // Troca para um feitiço específico por índice
    public void SwitchToSpell(int index)
    {
        if (index >= 0 && index < availableSpells.Count)
        {
            currentSpellIndex = index;
            UpdateCurrentSpellUI();
        }
    }
    
    // Atualiza todos os cooldowns dos feitiços
    private void UpdateSpellCooldowns()
    {
        foreach (Spell spell in availableSpells)
        {
            if (spell != null)
            {
                spell.UpdateCooldown();
            }
        }

        // Atualiza UI do cooldown
        if (spellUI != null && availableSpells.Count > 0)
        {
            spellUI.UpdateCooldown(availableSpells[currentSpellIndex]);
        }
    }
    
    // Regenera mana ao longo do tempo
    private void RegenerateMana()
    {
        if (currentMana < maxMana)
        {
            currentMana += manaRegenRate * Time.deltaTime;
            currentMana = Mathf.Min(currentMana, maxMana);

            if (spellUI != null)
            {
                spellUI.UpdateManaBar(currentMana, maxMana);
            }
        }
    }
    
    // Consome mana
    public void ConsumeMana(float amount)
    {
        currentMana -= amount;
        currentMana = Mathf.Max(currentMana, 0f);

        if (spellUI != null)
        {
            spellUI.UpdateManaBar(currentMana, maxMana);
        }
    }
    
    // Adiciona um novo feitiço ao arsenal do jogador
    public void AddSpell(Spell newSpell)
    {
        if (newSpell != null && !availableSpells.Contains(newSpell))
        {
            availableSpells.Add(newSpell);
            newSpell.Initialize(this, playerCamera);

            if (spellUI != null)
            {
                spellUI.UpdateSpellList(availableSpells);
            }
        }
    }
    
    // Atualiza a UI do feitiço atual
    private void UpdateCurrentSpellUI()
    {
        AudioManager.Instance?.PlayUISound(spellSwitchSound);

        if (spellUI != null && availableSpells.Count > 0)
        {
            spellUI.UpdateCurrentSpell(availableSpells[currentSpellIndex]);
            spellUI.HighlightSlot(currentSpellIndex); 
        }
    }
    
    // Retorna o feitiço atual
    public Spell GetCurrentSpell()
    {
        if (availableSpells.Count > 0)
        {
            return availableSpells[currentSpellIndex];
        }
        return null;
    }
    
    // Propriedade pública para acesso à mana atual
    public float CurrentMana => currentMana;
}