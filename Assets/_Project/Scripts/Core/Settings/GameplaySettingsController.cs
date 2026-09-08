using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

// Controla exclusivamente a parte de sensibilidade do mouse e seleção de
// crosshair da aba Gameplay. Não sabe nada sobre rebind de teclas - isso
// é responsabilidade do KeybindingsController.
public class GameplaySettingsController : MonoBehaviour
{
    [Header("Sensibilidade do Mouse")]
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private TMP_Text sensitivityValueText;
    [SerializeField] private float minSensitivity = 20f;
    [SerializeField] private float maxSensitivity = 300f;

    [Header("Crosshair")]
    [SerializeField] private TMP_Dropdown crosshairDropdown;
    [Tooltip("Mesma lista de sprites usada pelo CrosshairView, para popular o dropdown com nomes/prévia.")]
    [SerializeField] private Sprite[] availableCrosshairs;

    private const string PREF_SENSITIVITY = "mouse_sensitivity";
    private const string PREF_CROSSHAIR_INDEX = "crosshair_index";

    private void Start()
    {
        SetupSensitivitySlider();
        SetupCrosshairDropdown();
    }

    private void SetupSensitivitySlider()
    {
        if (sensitivitySlider == null) return;

        sensitivitySlider.minValue = minSensitivity;
        sensitivitySlider.maxValue = maxSensitivity;

        float savedValue = PlayerPrefs.GetFloat(PREF_SENSITIVITY, 100f);
        sensitivitySlider.SetValueWithoutNotify(savedValue);
        UpdateSensitivityText(savedValue);

        sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
    }

    private void OnSensitivityChanged(float value)
    {
        PlayerPrefs.SetFloat(PREF_SENSITIVITY, value);
        UpdateSensitivityText(value);

        // Aplica na câmera atual, se existir na cena carregada agora.
        MouseLook currentMouseLook = FindActiveMouseLook();
        currentMouseLook?.SetSensitivity(value);
    }

    private void UpdateSensitivityText(float value)
    {
        if (sensitivityValueText != null)
        {
            sensitivityValueText.text = Mathf.RoundToInt(value).ToString();
        }
    }

    // Busca pontual (não em Update) - só ocorre quando o jogador mexe no
    // slider de sensibilidade, não a cada frame.
    private MouseLook FindActiveMouseLook()
    {
        return FindFirstObjectByType<MouseLook>();
    }

    private void SetupCrosshairDropdown()
    {
        if (crosshairDropdown == null || availableCrosshairs == null) return;

        crosshairDropdown.ClearOptions();
        var options = new List<string>();
        for (int i = 0; i < availableCrosshairs.Length; i++)
        {
            options.Add($"Estilo {i + 1}");
        }
        crosshairDropdown.AddOptions(options);

        int savedIndex = PlayerPrefs.GetInt(PREF_CROSSHAIR_INDEX, 0);
        savedIndex = Mathf.Clamp(savedIndex, 0, options.Count - 1);
        crosshairDropdown.SetValueWithoutNotify(savedIndex);

        crosshairDropdown.onValueChanged.AddListener(OnCrosshairChanged);
    }

    private void OnCrosshairChanged(int index)
    {
        PlayerPrefs.SetInt(PREF_CROSSHAIR_INDEX, index);
        CrosshairView.Instance?.ApplyCrosshair(index);
    }
}