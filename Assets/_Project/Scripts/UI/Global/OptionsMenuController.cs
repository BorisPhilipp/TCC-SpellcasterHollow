using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace Project.UI.Global
{
    /// <summary>
    /// Painel de opções global e único, vivendo dentro do GameSystems.
    /// Qualquer cena (MainMenu, Pause, etc.) pode abrir/fechar este painel
    /// através de OptionsMenuController.Instance.
    /// Responsabilidade: mostrar/esconder o painel, navegar entre as abas
    /// (Audio/Video/Gameplay) e refletir os valores de volume no AudioManager.
    /// Não sabe quem o chamou.
    /// </summary>
    public class OptionsMenuController : MonoBehaviour
    {
        public static OptionsMenuController Instance { get; private set; }

        [Header("UI")]
        [SerializeField] private CanvasGroup canvasGroup;

        [Header("Abas")]
        [Tooltip("Painéis de conteúdo na ordem: 0 = Audio, 1 = Video, 2 = Gameplay.")]
        [SerializeField] private GameObject[] tabPanels;

        [Header("Sliders de Áudio")]
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Slider musicVolumeSlider;
        [SerializeField] private Slider sfxVolumeSlider;
        [SerializeField] private Slider uiVolumeSlider;
        [SerializeField] private Slider ambientVolumeSlider;

        private const int AUDIO_TAB_INDEX = 0;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Close();
        }

        private void Start()
        {
            InitializeAudioSliders();
            ShowTab(AUDIO_TAB_INDEX);
        }

        private void InitializeAudioSliders()
        {
            if (AudioManager.Instance == null)
            {
                Debug.LogWarning("[OptionsMenuController] AudioManager não encontrado ao inicializar sliders.");
                return;
            }

            BindSlider(masterVolumeSlider, AudioManager.Instance.masterVolume, AudioManager.Instance.SetMasterVolume);
            BindSlider(musicVolumeSlider, AudioManager.Instance.musicVolume, AudioManager.Instance.SetMusicVolume);
            BindSlider(sfxVolumeSlider, AudioManager.Instance.sfxVolume, AudioManager.Instance.SetSFXVolume);
            BindSlider(uiVolumeSlider, AudioManager.Instance.uiVolume, AudioManager.Instance.SetUIVolume);
            BindSlider(ambientVolumeSlider, AudioManager.Instance.ambientVolume, AudioManager.Instance.SetAmbientVolume);
        }

        private void BindSlider(Slider slider, float currentValue, UnityAction<float> onChanged)
        {
            if (slider == null) return;

            slider.SetValueWithoutNotify(currentValue);
            slider.onValueChanged.AddListener(onChanged);
        }

        /// <summary>
        /// Alterna qual aba está visível. Índices: 0 = Audio, 1 = Video, 2 = Gameplay.
        /// Chamado diretamente pelos botões de aba no Inspector (argumento estático por botão).
        /// </summary>
        public void ShowTab(int index)
        {
            if (tabPanels == null) return;

            for (int i = 0; i < tabPanels.Length; i++)
            {
                if (tabPanels[i] != null)
                {
                    tabPanels[i].SetActive(i == index);
                }
            }
        }

        /// <summary>Abre o painel de opções na aba de Áudio. Pode ser chamado de qualquer cena.</summary>
        public void Open()
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
            ShowTab(AUDIO_TAB_INDEX);
        }

        /// <summary>Fecha o painel de opções.</summary>
        public void Close()
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }
    }
}