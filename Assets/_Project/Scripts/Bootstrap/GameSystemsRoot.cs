using UnityEngine;

namespace Project.Core
{
    public class GameSystemsRoot : MonoBehaviour
    {
        public static GameSystemsRoot Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }
}