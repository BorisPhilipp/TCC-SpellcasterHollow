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

    [Header("Input")]
    [SerializeField] private InputHandler inputHandler;

    [Header("Áudio")]
    public AudioClip notEnoughManaSound;
    public AudioClip spellSwitchSound;

    [Header("Canalização (segurar o botão)")]
    [Tooltip("Tempo mínimo segurando o botão para diferenciar clique rápido de canalização.")]
    public float channelTapThreshold = 0.25f;

    private bool isChanneling = false;
    private float fireButtonHeldTime = 0f;

    private bool attackStartedThisFrame = false;
    private bool attackCanceledThisFrame = false;
    
    public event System.Action OnSpellCastPerformed;
    public event System.Action OnChannelStarted;
    public event System.Action OnChannelEnded;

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
        }

        if (availableSpells.Count > 0)
        {
            OnCurrentSpellIndexChanged?.Invoke(currentSpellIndex);
        }
    }

    private void OnEnable()
    {
        if (inputHandler != null)
        {
            inputHandler.OnAttackStarted += HandleAttackStarted;
            inputHandler.OnAttackCanceled += HandleAttackCanceled;
            inputHandler.OnSpellScrollPerformed += HandleSpellScroll;
            inputHandler.OnSpellSlotSelected += HandleSpellSlotSelected;
        }
    }

    private void OnDisable()
    {
        if (inputHandler != null)
        {
            inputHandler.OnAttackStarted -= HandleAttackStarted;
            inputHandler.OnAttackCanceled -= HandleAttackCanceled;
            inputHandler.OnSpellScrollPerformed -= HandleSpellScroll;
            inputHandler.OnSpellSlotSelected -= HandleSpellSlotSelected;
        }
    }

    private void HandleAttackStarted()
    {
        attackStartedThisFrame = true;
    }

    private void HandleAttackCanceled()
    {
        attackCanceledThisFrame = true;
    }

    private void HandleSpellScroll(float value)
    {
        if (isChanneling) return; // não permite trocar de feitiço durante canalização
        if (availableSpells.Count <= 1) return;

        if (value > 0f)
        {
            SwitchToNextSpell();
        }
        else if (value < 0f)
        {
            SwitchToPreviousSpell();
        }
    }

    private void HandleSpellSlotSelected(int index)
    {
        if (isChanneling) return; // não permite trocar de feitiço durante canalização
        SwitchToSpell(index);
    }

    private void Update()
    {
        HandleSpellCasting();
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

        bool isAttackHeld = inputHandler != null && inputHandler.IsAttackHeld;

        if (channeled == null)
        {
            // Comportamento original: clique único = conjuração imediata.
            if (attackStartedThisFrame)
            {
                CastCurrentSpell();
            }
            attackStartedThisFrame = false;
            attackCanceledThisFrame = false;
            return;
        }

        if (attackStartedThisFrame)
        {
            fireButtonHeldTime = 0f;
        }

        if (isAttackHeld)
        {
            fireButtonHeldTime += Time.deltaTime;

            if (!isChanneling && fireButtonHeldTime >= channelTapThreshold)
            {
                if (channeled.CanBeginChannel())
                {
                    isChanneling = true;
                    channeled.BeginChannel();
                    OnChannelStarted?.Invoke();
                }
            }
            else if (isChanneling)
            {
                channeled.ChannelTick(Time.deltaTime);
            }
        }

        if (attackCanceledThisFrame)
        {
            if (isChanneling)
            {
                isChanneling = false;
                channeled.EndChannel();
                OnChannelEnded?.Invoke();
            }
            else if (fireButtonHeldTime < channelTapThreshold)
            {
                CastCurrentSpell();
            }

            fireButtonHeldTime = 0f;
        }

        attackStartedThisFrame = false;
        attackCanceledThisFrame = false;
    }

    public void CastCurrentSpell()
    {
        if (availableSpells.Count == 0) return;

        Spell currentSpell = availableSpells[currentSpellIndex];
        if (currentSpell == null) return;

        if (currentSpell.CanCast())
        {
            currentSpell.Cast();
            OnSpellCastPerformed?.Invoke();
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
        }
    }

    private void UpdateCurrentSpellUI()
    {
        AudioManager.Instance?.PlayUISound(spellSwitchSound);
        OnCurrentSpellIndexChanged?.Invoke(currentSpellIndex);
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
    
    // Disparado sempre que o feitiço atualmente selecionado muda (por índice).
    // Usado por sistemas de UI desacoplados (ex: SpellSlotUI) que só precisam
    // reagir à mudança, sem consultar o PlayerSpellCaster a cada frame.
    public event System.Action<int> OnCurrentSpellIndexChanged;
}