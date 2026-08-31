using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project.Core.Loading
{
    /// Responsável exclusivamente pela lógica de carregamento de cenas:
    /// controle de estado, SceneManager.LoadSceneAsync e progresso.
    /// Não sabe nada sobre UI - apenas expõe eventos que a UI pode escutar.
    public class LoadingManager : MonoBehaviour
    {
        public static LoadingManager Instance { get; private set; }

        public LoadingState State { get; private set; } = LoadingState.Idle;
        public bool IsLoading => State == LoadingState.Loading;

        /// Disparado quando um carregamento começa.
        public event Action OnLoadStarted;

        /// Disparado a cada frame com o progresso normalizado (0 a 1).
        public event Action<float> OnLoadProgress;
        
        /// Disparado quando o carregamento chega a 100% e está pronto para
        /// ativar a cena. Ponto de extensão para um futuro fade: algo pode
        /// escutar este evento e atrasar a ativação real da cena.
        public event Action OnLoadReadyToActivate;

        /// Disparado depois que a nova cena foi ativada.
        public event Action OnLoadCompleted;

        private AsyncOperation _currentOperation;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }
        
        /// Solicita o carregamento assíncrono de uma cena pelo nome.
        /// Ignorado silenciosamente (com aviso no Console) se já houver
        /// um carregamento em andamento.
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

        private IEnumerator LoadSceneRoutine(string sceneName)
        {
            State = LoadingState.Loading;
            OnLoadStarted?.Invoke();

            _currentOperation = SceneManager.LoadSceneAsync(sceneName);

            // Trava a ativação da cena até estarmos prontos (isso é o que
            // permite, no futuro, sincronizar com um fade antes de mostrar
            // a nova cena).
            _currentOperation.allowSceneActivation = false;

            // Unity reporta progresso de 0 a 0.9 durante o carregamento e
            // trava em 0.9 até allowSceneActivation ser true. Por isso
            // normalizamos dividindo por 0.9.
            while (_currentOperation.progress < 0.9f)
            {
                float normalizedProgress = Mathf.Clamp01(_currentOperation.progress / 0.9f);
                OnLoadProgress?.Invoke(normalizedProgress);
                yield return null;
            }

            OnLoadProgress?.Invoke(1f);
            OnLoadReadyToActivate?.Invoke();

            // Por enquanto ativamos imediatamente. Quando o fade existir,
            // este ponto pode esperar um sinal externo (ex: fade concluído)
            // antes de liberar a ativação.
            _currentOperation.allowSceneActivation = true;

            // Espera a ativação de fato acontecer.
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