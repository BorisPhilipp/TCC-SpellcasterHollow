using UnityEngine;
using Project.Core.Loading;

namespace Project.Debugging
{
    /// Script TEMPORÁRIO só para validar o LoadingManager antes da UI existir.
    /// Remover quando a LoadingScreenView estiver pronta e integrada.
    public class LoadingManagerTester : MonoBehaviour
    {
        [SerializeField] private string sceneToLoad = "Debug_0Level";

        private void OnEnable()
        {
            LoadingManager.Instance.OnLoadStarted += () =>
                Debug.Log("[Teste] Carregamento iniciado.");

            LoadingManager.Instance.OnLoadProgress += progress =>
                Debug.Log($"[Teste] Progresso: {progress * 100f:F0}%");

            LoadingManager.Instance.OnLoadReadyToActivate += () =>
                Debug.Log("[Teste] Pronto para ativar (gancho do futuro fade).");

            LoadingManager.Instance.OnLoadCompleted += () =>
                Debug.Log("[Teste] Carregamento concluído.");
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.L))
            {
                LoadingManager.Instance.LoadScene(sceneToLoad);
            }
        }
    }
}