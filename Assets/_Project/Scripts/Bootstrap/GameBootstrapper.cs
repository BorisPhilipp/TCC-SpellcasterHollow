using System.Collections;
using UnityEngine;
using Project.Core;
using Project.Core.Loading;

namespace Project.Bootstrap
{
    /// <summary>
    /// Garante que o GameSystems exista antes de qualquer coisa acontecer.
    /// Pode ser usado tanto na cena Bootstrap (ponto de entrada real do
    /// jogo) quanto em qualquer outra cena que precise ser testável
    /// diretamente pelo Editor (ex: MainMenu) sem passar pela Bootstrap.
    /// </summary>
    public class GameBootstrapper : MonoBehaviour
    {
        [SerializeField] private GameSystemsRoot gameSystemsPrefab;

        [Header("Fluxo inicial")]
        [Tooltip("Se marcado, carrega automaticamente a cena abaixo após " +
                 "garantir que o GameSystems existe. Deixe desmarcado em " +
                 "cenas que já SÃO o destino (ex: MainMenu), e marcado " +
                 "apenas na cena Bootstrap.")]
        [SerializeField] private bool loadInitialSceneOnStart = true;
        [SerializeField] private string initialSceneName = "MainMenu";

        private void Awake()
        {
            EnsureGameSystemsExists();
        }

        private IEnumerator Start()
        {
            if (!loadInitialSceneOnStart) yield break;

            // Garante que todos os componentes do GameSystems (incluindo a
            // LoadingScreenView) já executaram seu Start() e se inscreveram
            // nos eventos do LoadingManager antes do primeiro carregamento.
            yield return null;

            LoadInitialScene();
        }

        private void EnsureGameSystemsExists()
        {
            if (GameSystemsRoot.Instance != null)
            {
                return;
            }

            if (gameSystemsPrefab == null)
            {
                Debug.LogError("[GameBootstrapper] Prefab do GameSystems não atribuído no Inspector.");
                return;
            }

            Instantiate(gameSystemsPrefab);
        }

        private void LoadInitialScene()
        {
            if (string.IsNullOrEmpty(initialSceneName))
            {
                Debug.LogWarning("[GameBootstrapper] Nenhuma cena inicial configurada.");
                return;
            }

            if (LoadingManager.Instance == null)
            {
                Debug.LogError("[GameBootstrapper] LoadingManager não encontrado — " +
                                "verifique se o GameSystems foi instanciado corretamente.");
                return;
            }

            LoadingManager.Instance.LoadScene(initialSceneName);
        }
    }
}