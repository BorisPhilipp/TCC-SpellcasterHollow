using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Responsável exclusivamente pela apresentação visual da barra de vida.
// Não conhece PlayerHealth - apenas recebe valores prontos para exibir.
// Mesmo padrão do SpellUI para a barra de mana.
public class HealthBarView : MonoBehaviour
{
    [Header("Barra de Vida")]
    public Slider healthSlider;
    public TextMeshProUGUI healthText;
    public Image healthFillImage;
    public Gradient healthColorGradient;

    public void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        if (healthText != null)
        {
            healthText.text = $"{Mathf.RoundToInt(currentHealth)} / {Mathf.RoundToInt(maxHealth)}";
        }

        if (healthFillImage != null && healthColorGradient != null)
        {
            float healthPercent = maxHealth > 0f ? currentHealth / maxHealth : 0f;
            healthFillImage.color = healthColorGradient.Evaluate(healthPercent);
        }
    }
}