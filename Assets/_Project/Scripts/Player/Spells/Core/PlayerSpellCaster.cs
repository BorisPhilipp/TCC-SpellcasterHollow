using UnityEngine;
using System.Collections.Generic;

// Gerencia o sistema de conjuração de feitiços do jogador.
// Controla mana, seleção de feitiços e execução de habilidades.
public class PlayerSpellCaster : MonoBehaviour
{
    [Header("Sistema de Mana")]
    public float maxMana = 100f;
    public float currentMana = 100f;
    public float manaRegenRate = 5f;

    [Header("Feitiços Disponíveis")]
    public List<Spell> availableSpells = new List<Spell>();
    private int currentSpellIndex = 0;

    [Header("Referências")]
    public Camera playerCamera;
    public Transform spellCastPoint;

    [Header("UI")]
    public SpellUI spellUI;

    [Header("Áudio")]
    public AudioClip notEnoughManaSound;
    public AudioClip spellSwitchSound;

    [Header("Canalização (segurar o botão)")]
    [Tooltip("Tempo mínimo segurando o botão para diferenciar clique rápido de canalização.")]
    public float channelTapThreshold = 0.25f;

    private bool isChanneling = false;
    private float fireButtonHeldTime = 0f;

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
            spellUI.UpdateSpellList(availableSpells);

            if (availableSpells.Count > 0)
            {
                spellUI.UpdateCurrentSpell(availableSpells[currentSpellIndex]);
                spellUI.HighlightSlot(currentSpellIndex);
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

    // Gerencia a conjuração de feitiços, diferenciando clique rápido de
    // canalização (segurar o botão) de forma genérica - funciona para
    // qualquer feitiço que implemente IChanneledSpell, sem lógica
    // específica de nenhum feitiço em particular aqui.
    private void HandleSpellCasting()
    {
        Spell currentSpell = GetCurrentSpell();
        IChanneledSpell channeled = currentSpell as IChanneledSpell;

        if (channeled == null)
        {
            // Comportamento original: clique único = conjuração imediata.
            if (Input.GetButtonDown("Fire1"))
            {
                CastCurrentSpell();
            }
            return;
        }

        if (Input.GetButtonDown("Fire1"))
        {
            fireButtonHeldTime = 0f;
        }

        if (Input.GetButton("Fire1"))
        {
            fireButtonHeldTime += Time.deltaTime;

            if (!isChanneling && fireButtonHeldTime >= channelTapThreshold)
            {
                if (channeled.CanBeginChannel())
                {
                    isChanneling = true;
                    channeled.BeginChannel();
                }
            }
            else if (isChanneling)
            {
                channeled.ChannelTick(Time.deltaTime);
            }
        }

        if (Input.GetButtonUp("Fire1"))
        {
            if (isChanneling)
            {
                isChanneling = false;
                channeled.EndChannel();
            }
            else if (fireButtonHeldTime < channelTapThreshold)
            {
                // Botão solto antes do limiar de canalização = clique rápido.
                CastCurrentSpell();
            }

            fireButtonHeldTime = 0f;
        }
    }

    private void HandleSpellSwitching()
    {
        if (isChanneling) return; // não permite trocar de feitiço durante canalização
        if (availableSpells.Count <= 1) return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f)
        {
            SwitchToNextSpell();
        }
        else if (scroll < 0f)
        {
            SwitchToPreviousSpell();
        }

        for (int i = 0; i < Mathf.Min(9, availableSpells.Count); i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                SwitchToSpell(i);
            }
        }
    }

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
            if (currentMana < currentSpell.manaCost)
            {
                Debug.Log("Mana insuficiente!");
                AudioManager.Instance?.PlayUISound(notEnoughManaSound);

                if (spellUI != null)
                {
                    spellUI.ShowNotEnoughMana();
                }
            }
        }
    }

    public void SwitchToNextSpell()
    {
        currentSpellIndex = (currentSpellIndex + 1) % availableSpells.Count;
        UpdateCurrentSpellUI();
    }

    public void SwitchToPreviousSpell()
    {
        currentSpellIndex--;
        if (currentSpellIndex < 0)
        {
            currentSpellIndex = availableSpells.Count - 1;
        }
        UpdateCurrentSpellUI();
    }

    public void SwitchToSpell(int index)
    {
        if (index >= 0 && index < availableSpells.Count)
        {
            currentSpellIndex = index;
            UpdateCurrentSpellUI();
        }
    }

    private void UpdateSpellCooldowns()
    {
        foreach (Spell spell in availableSpells)
        {
            if (spell != null)
            {
                spell.UpdateCooldown();
            }
        }

        if (spellUI != null && availableSpells.Count > 0)
        {
            spellUI.UpdateCooldown(availableSpells[currentSpellIndex]);
        }
    }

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

    public void ConsumeMana(float amount)
    {
        currentMana -= amount;
        currentMana = Mathf.Max(currentMana, 0f);

        if (spellUI != null)
        {
            spellUI.UpdateManaBar(currentMana, maxMana);
        }
    }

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

    private void UpdateCurrentSpellUI()
    {
        AudioManager.Instance?.PlayUISound(spellSwitchSound);

        if (spellUI != null && availableSpells.Count > 0)
        {
            spellUI.UpdateCurrentSpell(availableSpells[currentSpellIndex]);
            spellUI.HighlightSlot(currentSpellIndex);
        }
    }

    public Spell GetCurrentSpell()
    {
        if (availableSpells.Count > 0)
        {
            return availableSpells[currentSpellIndex];
        }
        return null;
    }

    public float CurrentMana => currentMana;
}