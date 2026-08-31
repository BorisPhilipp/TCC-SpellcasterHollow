using UnityEngine;
using Project.Core;

namespace Project.Bootstrap
{
    public class GameBootstrapper : MonoBehaviour
    {
        [SerializeField] private GameSystemsRoot gameSystemsPrefab;

        private void Awake()
        {
            EnsureGameSystemsExists();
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
    }
}