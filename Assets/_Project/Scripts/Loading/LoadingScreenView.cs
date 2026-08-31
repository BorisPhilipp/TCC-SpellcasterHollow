using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Project.Core.Loading
{
    /// <summary>
    /// Responsável exclusivamente pela interface da tela de loading:
    /// mostrar/esconder, atualizar barra e percentual, exibir dicas.
    /// Não conhece SceneManager nem decide quando carregar algo -
    /// apenas reage aos eventos do LoadingManager.
    /// </summary>
    public class LoadingScreenView : MonoBehaviour
    {
        [Header("Referências de UI")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Slider progressBar;
        [SerializeField] private TMP_Text percentageText;
        [SerializeField] private TMP_Text tipText;

        [Header("Dicas")]
        [Tooltip("Lista de dicas exibidas aleatoriamente ao mostrar a tela de loading.")]
        [SerializeField] private string[] tips;

        private void Start()
        {
            // Nesse ponto o LoadingManager já existe (Awake de todos os
            // objetos do prefab já rodou antes de qualquer Start).
            if (LoadingManager.Instance == null)
            {
                Debug.LogError("[LoadingScreenView] LoadingManager não encontrado.");
                return;
            }

            LoadingManager.Instance.OnLoadStarted += HandleLoadStarted;
            LoadingManager.Instance.OnLoadProgress += HandleLoadProgress;
            LoadingManager.Instance.OnLoadCompleted += HandleLoadCompleted;

            Hide();
        }

        private void OnDestroy()
        {
            if (LoadingManager.Instance == null) return;

            LoadingManager.Instance.OnLoadStarted -= HandleLoadStarted;
            LoadingManager.Instance.OnLoadProgress -= HandleLoadProgress;
            LoadingManager.Instance.OnLoadCompleted -= HandleLoadCompleted;
        }

        private void HandleLoadStarted()
        {
            ShowRandomTip();
            SetProgress(0f);
            Show();
        }

        private void HandleLoadProgress(float normalizedProgress)
        {
            SetProgress(normalizedProgress);
        }

        private void HandleLoadCompleted()
        {
            Hide();
        }

        private void Show()
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = false; // é uma tela informativa, não interativa
        }

        private void Hide()
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }

        private void SetProgress(float normalizedProgress)
        {
            if (progressBar != null)
            {
                progressBar.value = normalizedProgress;
            }

            if (percentageText != null)
            {
                percentageText.text = $"{Mathf.RoundToInt(normalizedProgress * 100f)}%";
            }
        }

        private void ShowRandomTip()
        {
            if (tipText == null || tips == null || tips.Length == 0) return;

            int index = Random.Range(0, tips.Length);
            tipText.text = tips[index];
        }
    }
}