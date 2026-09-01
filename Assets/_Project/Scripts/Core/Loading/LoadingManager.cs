using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project.Core.Loading
{
    /// <summary>
    /// Responsável exclusivamente pela lógica de carregamento de cenas:
    /// controle de estado, SceneManager.LoadSceneAsync e progresso.
    /// Não sabe nada sobre UI - apenas expõe eventos que a UI pode escutar,
    /// incluindo um mecanismo para segurar a ativação da cena (usado pelo fade).
    /// </summary>
    public class LoadingManager : MonoBehaviour
    {
        public static LoadingManager Instance { get; private set; }

        public LoadingState State { get; private set; } = LoadingState.Idle;
        public bool IsLoading => State == LoadingState.Loading;

        public event Action OnLoadStarted;
        public event Action<float> OnLoadProgress;

        /// <summary>
        /// Disparado quando o carregamento chegou a 100%. Quem escutar este
        /// evento pode chamar RequestActivationHold() para atrasar a troca
        /// de cena (ex: aguardar um fade terminar de cobrir a tela).
        /// </summary>
        public event Action OnLoadReadyToActivate;
        public event Action OnLoadCompleted;

        private AsyncOperation _currentOperation;
        private int _activationHoldCount;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void LoadScene(string sceneName)
        {
            if (IsLoading)
            {
                Debug.LogWarning($"[LoadingManager] Carregamento de '{sceneName}' ignorado: " +
                                  $"já existe um carregamento em andamento.");
                return;
            }

            StartCoroutine(LoadSceneRoutine(sceneName));
        }

        /// <summary>
        /// Pede para adiar a ativação da cena carregada. Deve ser
        /// obrigatoriamente pareado com uma chamada a ReleaseActivationHold(),
        /// senão o carregamento nunca conclui.
        /// </summary>
        public void RequestActivationHold()
        {
            _activationHoldCount++;
        }

        public void ReleaseActivationHold()
        {
            _activationHoldCount = Mathf.Max(0, _activationHoldCount - 1);
        }

        private IEnumerator LoadSceneRoutine(string sceneName)
        {
            State = LoadingState.Loading;
            _activationHoldCount = 0;
            OnLoadStarted?.Invoke();

            _currentOperation = SceneManager.LoadSceneAsync(sceneName);
            _currentOperation.allowSceneActivation = false;

            while (_currentOperation.progress < 0.9f)
            {
                float normalizedProgress = Mathf.Clamp01(_currentOperation.progress / 0.9f);
                OnLoadProgress?.Invoke(normalizedProgress);
                yield return null;
            }

            OnLoadProgress?.Invoke(1f);
            OnLoadReadyToActivate?.Invoke();

            // Dá um frame para quem escutou o evento acima chamar
            // RequestActivationHold() antes de checarmos o contador.
            yield return null;

            while (_activationHoldCount > 0)
            {
                yield return null;
            }

            _currentOperation.allowSceneActivation = true;

            while (!_currentOperation.isDone)
            {
                yield return null;
            }

            _currentOperation = null;
            State = LoadingState.Idle;
            OnLoadCompleted?.Invoke();
        }
    }
}