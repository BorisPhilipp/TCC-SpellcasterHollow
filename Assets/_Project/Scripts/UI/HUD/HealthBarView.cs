using UnityEngine;
using UnityEngine.UI;
using TMPro;

// mostra os valores de vida representados pela barra de vida.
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