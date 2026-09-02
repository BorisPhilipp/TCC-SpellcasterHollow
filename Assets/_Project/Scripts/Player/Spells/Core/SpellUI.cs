using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

// Gerencia a interface do usuário para o sistema de feitiços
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
    private int selectedSlotIndex = -1;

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
        if (indicatorTimer > 0)
        {
            indicatorTimer -= Time.deltaTime;
            if (indicatorTimer <= 0 && notEnoughManaIndicator != null)
            {
                notEnoughManaIndicator.SetActive(false);
            }
        }
    }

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

        if (manaFillImage != null && manaColorGradient != null)
        {
            float manaPercent = currentMana / maxMana;
            manaFillImage.color = manaColorGradient.Evaluate(manaPercent);
        }
    }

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

        if (cooldownOverlay != null)
        {
            cooldownOverlay.fillAmount = 0f;
        }

        if (cooldownText != null)
        {
            cooldownText.text = "";
        }
    }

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
            cooldownText.text = cooldownProgress > 0 ? spell.currentCooldown.ToString("F1") + "s" : "";
        }
    }

    // Cria os slots visuais para a lista de feitiços disponíveis.
    // Deve ser chamado tanto na inicialização quanto sempre que a lista mudar
    // (ex: PlayerSpellCaster.AddSpell). Preserva o destaque do feitiço
    // selecionado, se souber qual é (via HighlightSlot).
    public void UpdateSpellList(List<Spell> spells)
    {
        foreach (SpellSlot slot in spellSlots)
        {
            if (slot != null)
                Destroy(slot.gameObject);
        }
        spellSlots.Clear();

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

        // Reaplica o destaque, já que os slots foram recriados do zero.
        HighlightSlot(selectedSlotIndex);
    }

    // Destaca visualmente qual slot corresponde ao feitiço atualmente
    // selecionado. Chamado pelo PlayerSpellCaster sempre que o índice muda.
    public void HighlightSlot(int index)
    {
        selectedSlotIndex = index;

        for (int i = 0; i < spellSlots.Count; i++)
        {
            if (spellSlots[i] != null)
            {
                spellSlots[i].SetSelected(i == index);
            }
        }
    }

    public void ShowNotEnoughMana()
    {
        if (notEnoughManaIndicator != null)
        {
            notEnoughManaIndicator.SetActive(true);
            indicatorTimer = indicatorDuration;
        }
    }
}

// Componente para um slot individual de feitiço na UI
public class SpellSlot : MonoBehaviour
{
    public Image spellIcon;
    public TextMeshProUGUI spellNumber;
    public Image cooldownOverlay;
    [Tooltip("Objeto de destaque exibido quando este slot é o feitiço selecionado (ex: borda, brilho).")]
    public GameObject selectedHighlight;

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

        SetSelected(false);
    }

    public void SetSelected(bool selected)
    {
        if (selectedHighlight != null)
        {
            selectedHighlight.SetActive(selected);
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