using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Gerencia a interface do usuário para o sistema de feitiços.
// Responsabilidade única: barra de mana + indicador de mana insuficiente.
// Seleção/destaque de feitiço e cooldown por ícone ficam no SpellSlotUI.
public class SpellUI : MonoBehaviour
{
    [Header("Barra de Mana")]
    public Slider manaSlider;
    public TextMeshProUGUI manaText;
    public Image manaFillImage;
    public Gradient manaColorGradient;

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

    public void ShowNotEnoughMana()
    {
        if (notEnoughManaIndicator != null)
        {
            notEnoughManaIndicator.SetActive(true);
            indicatorTimer = indicatorDuration;
        }
    }
}