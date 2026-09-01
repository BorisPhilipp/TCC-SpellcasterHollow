using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Project.Core.Loading
{
    /// <summary>
    /// Responsável pela interface da tela de loading: barra, percentual,
    /// dicas e o fade de entrada/saída. Não conhece SceneManager - apenas
    /// reage aos eventos do LoadingManager e, quando necessário, pede para
    /// segurar a ativação da cena até o fade terminar.
    /// </summary>
    public class LoadingScreenView : MonoBehaviour
    {
        [Header("Referências de UI")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Slider progressBar;
        [SerializeField] private TMP_Text percentageText;
        [SerializeField] private TMP_Text tipText;

        [Header("Dicas")]
        [SerializeField] private string[] tips;

        [Header("Fade")]
        [Tooltip("Duração do fade que cobre a tela ao iniciar um carregamento.")]
        [SerializeField] private float fadeInDuration = 0.4f;
        [Tooltip("Duração do fade que revela a nova cena ao concluir o carregamento.")]
        [SerializeField] private float fadeOutDuration = 0.4f;

        private Coroutine _fadeRoutine;

        private void Awake()
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }

        private void Start()
        {
            if (LoadingManager.Instance == null)
            {
                Debug.LogError("[LoadingScreenView] LoadingManager não encontrado.");
                return;
            }

            LoadingManager.Instance.OnLoadStarted += HandleLoadStarted;
            LoadingManager.Instance.OnLoadProgress += HandleLoadProgress;
            LoadingManager.Instance.OnLoadReadyToActivate += HandleLoadReadyToActivate;
            LoadingManager.Instance.OnLoadCompleted += HandleLoadCompleted;
        }

        private void OnDestroy()
        {
            if (LoadingManager.Instance == null) return;

            LoadingManager.Instance.OnLoadStarted -= HandleLoadStarted;
            LoadingManager.Instance.OnLoadProgress -= HandleLoadProgress;
            LoadingManager.Instance.OnLoadReadyToActivate -= HandleLoadReadyToActivate;
            LoadingManager.Instance.OnLoadCompleted -= HandleLoadCompleted;
        }

        private void HandleLoadStarted()
        {
            ShowRandomTip();
            SetProgress(0f);
            StartFade(1f, fadeInDuration);
        }

        private void HandleLoadProgress(float normalizedProgress)
        {
            SetProgress(normalizedProgress);
        }

        private void HandleLoadReadyToActivate()
        {
            // Caso comum: o carregamento demorou mais que o fade, então a
            // tela já está 100% coberta - nada a segurar.
            if (canvasGroup.alpha >= 1f - 0.001f && _fadeRoutine == null)
            {
                return;
            }

            // Caso raro (cena muito leve, carrega mais rápido que o fade):
            // segura a ativação até o fade terminar de cobrir a tela.
            LoadingManager.Instance.RequestActivationHold();
            StartFade(1f, fadeInDuration, () => LoadingManager.Instance.ReleaseActivationHold());
        }

        private void HandleLoadCompleted()
        {
            StartFade(0f, fadeOutDuration, () => canvasGroup.blocksRaycasts = false);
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

            int index = UnityEngine.Random.Range(0, tips.Length);
            tipText.text = tips[index];
        }

        private void StartFade(float targetAlpha, float duration, Action onComplete = null)
        {
            if (_fadeRoutine != null)
            {
                StopCoroutine(_fadeRoutine);
            }

            _fadeRoutine = StartCoroutine(FadeRoutine(targetAlpha, duration, onComplete));
        }

        private IEnumerator FadeRoutine(float targetAlpha, float duration, Action onComplete)
        {
            canvasGroup.blocksRaycasts = true;

            float startAlpha = canvasGroup.alpha;
            float t = 0f;

            if (duration <= 0f)
            {
                canvasGroup.alpha = targetAlpha;
            }
            else
            {
                while (t < duration)
                {
                    t += Time.unscaledDeltaTime;
                    canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, t / duration);
                    yield return null;
                }

                canvasGroup.alpha = targetAlpha;
            }

            _fadeRoutine = null;
            onComplete?.Invoke();
        }
    }
}