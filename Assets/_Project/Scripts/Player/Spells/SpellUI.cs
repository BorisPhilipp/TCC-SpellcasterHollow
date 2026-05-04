using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Gerencia a interface do usuário para o sistema de feitiços
/// </summary>
public class SpellUI : MonoBehaviour
{
    [Header("Barra de Mana")]
    public Slider manaSlider;
    public TextMeshProUGUI manaText;
    public Image manaFillImage;
    public Gradient manaColorGradient;
    
    [Header("Feitiço Atual")]
    public Image currentSpellIcon;
    public TextMeshProUGUI currentSpellName;
    public Image cooldownOverlay;
    public TextMeshProUGUI cooldownText;
    
    [Header("Lista de Feitiços")]
    public Transform spellListContainer;
    public GameObject spellSlotPrefab;
    private List<SpellSlot> spellSlots = new List<SpellSlot>();
    
    [Header("Indicador de Mana Insuficiente")]
    public GameObject notEnoughManaIndicator;
    public float indicatorDuration = 0.5f;
    private float indicatorTimer = 0f;
    
    private PlayerSpellCaster playerCaster;
    
    public void Initialize(PlayerSpellCaster caster)
    {
        playerCaster = caster;
        
        if (notEnoughManaIndicator != null)
        {
            notEnoughManaIndicator.SetActive(false);
        }
    }
    
    private void Update()
    {
        // Atualiza indicador de mana insuficiente
        if (indicatorTimer > 0)
        {
            indicatorTimer -= Time.deltaTime;
            if (indicatorTimer <= 0 && notEnoughManaIndicator != null)
            {
                notEnoughManaIndicator.SetActive(false);
            }
        }
    }
    
    /// <summary>
    /// Atualiza a barra de mana
    /// </summary>
    public void UpdateManaBar(float currentMana, float maxMana)
    {
        if (manaSlider != null)
        {
            manaSlider.maxValue = maxMana;
            manaSlider.value = currentMana;
        }
        
        if (manaText != null)
        {
            manaText.text = $"{Mathf.RoundToInt(currentMana)} / {Mathf.RoundToInt(maxMana)}";
        }
        
        // Atualiza cor da barra baseado na porcentagem
        if (manaFillImage != null && manaColorGradient != null)
        {
            float manaPercent = currentMana / maxMana;
            manaFillImage.color = manaColorGradient.Evaluate(manaPercent);
        }
    }
    
    /// <summary>
    /// Atualiza a exibição do feitiço atual
    /// </summary>
    public void UpdateCurrentSpell(Spell spell)
    {
        if (spell == null) return;
        
        if (currentSpellIcon != null && spell.spellIcon != null)
        {
            currentSpellIcon.sprite = spell.spellIcon;
            currentSpellIcon.enabled = true;
        }
        
        if (currentSpellName != null)
        {
            currentSpellName.text = spell.spellName;
        }
        
        // Reseta cooldown visual
        if (cooldownOverlay != null)
        {
            cooldownOverlay.fillAmount = 0f;
        }
        
        if (cooldownText != null)
        {
            cooldownText.text = "";
        }
    }
    
    /// <summary>
    /// Atualiza o visual do cooldown
    /// </summary>
    public void UpdateCooldown(Spell spell)
    {
        if (spell == null) return;
        
        float cooldownProgress = spell.GetCooldownProgress();
        
        if (cooldownOverlay != null)
        {
            cooldownOverlay.fillAmount = cooldownProgress;
        }
        
        if (cooldownText != null)
        {
            if (cooldownProgress > 0)
            {
                cooldownText.text = spell.currentCooldown.ToString("F1") + "s";
            }
            else
            {
                cooldownText.text = "";
            }
        }
    }
    
    /// <summary>
    /// Atualiza a lista de feitiços disponíveis
    /// </summary>
    public void UpdateSpellList(List<Spell> spells)
    {
        // Limpa slots existentes
        foreach (SpellSlot slot in spellSlots)
        {
            if (slot != null)
                Destroy(slot.gameObject);
        }
        spellSlots.Clear();
        
        // Cria novos slots
        if (spellListContainer != null && spellSlotPrefab != null)
        {
            for (int i = 0; i < spells.Count; i++)
            {
                GameObject slotObj = Instantiate(spellSlotPrefab, spellListContainer);
                SpellSlot slot = slotObj.GetComponent<SpellSlot>();
                
                if (slot != null)
                {
                    slot.Setup(spells[i], i + 1);
                    spellSlots.Add(slot);
                }
            }
        }
    }
    
    /// <summary>
    /// Mostra indicador de mana insuficiente
    /// </summary>
    public void ShowNotEnoughMana()
    {
        if (notEnoughManaIndicator != null)
        {
            notEnoughManaIndicator.SetActive(true);
            indicatorTimer = indicatorDuration;
        }
    }
}

/// <summary>
/// Componente para um slot individual de feitiço na UI
/// </summary>
public class SpellSlot : MonoBehaviour
{
    public Image spellIcon;
    public TextMeshProUGUI spellNumber;
    public Image cooldownOverlay;
    
    private Spell spell;
    
    public void Setup(Spell spellData, int number)
    {
        spell = spellData;
        
        if (spellIcon != null && spell.spellIcon != null)
        {
            spellIcon.sprite = spell.spellIcon;
        }
        
        if (spellNumber != null)
        {
            spellNumber.text = number.ToString();
        }
    }
    
    private void Update()
    {
        if (spell != null && cooldownOverlay != null)
        {
            cooldownOverlay.fillAmount = spell.GetCooldownProgress();
        }
    }
}