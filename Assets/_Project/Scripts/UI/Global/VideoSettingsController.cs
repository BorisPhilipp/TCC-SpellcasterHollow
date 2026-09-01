using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace Project.UI.Global
{
    // Controla exclusivamente a aba de Vídeo do OptionsMenu: qualidade
    // gráfica (Baixo/Médio/Alto) e resolução de tela. Não sabe nada sobre
    // navegação de abas nem sobre áudio - isso é responsabilidade do
    // OptionsMenuController.
    public class VideoSettingsController : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private TMP_Dropdown qualityDropdown;
        [SerializeField] private TMP_Dropdown resolutionDropdown;

        private Resolution[] _availableResolutions;

        private const string PREF_QUALITY_INDEX = "video_quality_index";
        private const string PREF_RESOLUTION_INDEX = "video_resolution_index";

        private void Start()
        {
            SetupQualityDropdown();
            SetupResolutionDropdown();
        }

        // ---------------------------------------------------------------
        // QUALIDADE GRÁFICA
        // ---------------------------------------------------------------

        private void SetupQualityDropdown()
        {
            if (qualityDropdown == null) return;

            qualityDropdown.ClearOptions();
            var options = new List<string> { "Baixo", "Médio", "Alto" };
            qualityDropdown.AddOptions(options);

            int savedIndex = PlayerPrefs.GetInt(PREF_QUALITY_INDEX, QualitySettings.GetQualityLevel());
            savedIndex = Mathf.Clamp(savedIndex, 0, options.Count - 1);

            QualitySettings.SetQualityLevel(savedIndex, true);
            qualityDropdown.SetValueWithoutNotify(savedIndex);
            qualityDropdown.onValueChanged.AddListener(SetQualityLevel);
        }

        // Ligado ao evento OnValueChanged do QualityDropdown.
        public void SetQualityLevel(int index)
        {
            QualitySettings.SetQualityLevel(index, true);
            PlayerPrefs.SetInt(PREF_QUALITY_INDEX, index);
        }

        // ---------------------------------------------------------------
        // RESOLUÇÃO
        // ---------------------------------------------------------------

        private void SetupResolutionDropdown()
        {
            if (resolutionDropdown == null) return;

            _availableResolutions = GetDistinctResolutions();

            resolutionDropdown.ClearOptions();
            var options = new List<string>();
            int currentResolutionIndex = 0;

            for (int i = 0; i < _availableResolutions.Length; i++)
            {
                Resolution res = _availableResolutions[i];
                options.Add($"{res.width} x {res.height}");

                if (res.width == Screen.currentResolution.width &&
                    res.height == Screen.currentResolution.height)
                {
                    currentResolutionIndex = i;
                }
            }

            resolutionDropdown.AddOptions(options);

            int savedIndex = PlayerPrefs.GetInt(PREF_RESOLUTION_INDEX, currentResolutionIndex);
            savedIndex = Mathf.Clamp(savedIndex, 0, options.Count - 1);

            resolutionDropdown.SetValueWithoutNotify(savedIndex);
            resolutionDropdown.onValueChanged.AddListener(SetResolution);
        }

        // Ligado ao evento OnValueChanged do ResolutionDropdown.
        public void SetResolution(int index)
        {
            if (_availableResolutions == null || index < 0 || index >= _availableResolutions.Length) return;

            Resolution res = _availableResolutions[index];
            Screen.SetResolution(res.width, res.height, Screen.fullScreenMode);
            PlayerPrefs.SetInt(PREF_RESOLUTION_INDEX, index);
        }
        
        // Screen.resolutions retorna uma entrada por combinação de
        // resolução E taxa de atualização (ex: 1920x1080@60 e 1920x1080@144
        // aparecem separados). Para o dropdown, agrupamos por largura/altura
        // apenas, evitando entradas duplicadas visualmente.
        private Resolution[] GetDistinctResolutions()
        {
            Resolution[] all = Screen.resolutions;
            var seen = new HashSet<(int width, int height)>();
            var distinct = new List<Resolution>();

            foreach (Resolution res in all)
            {
                var key = (res.width, res.height);
                if (seen.Add(key))
                {
                    distinct.Add(res);
                }
            }

            return distinct.ToArray();
        }
    }
}