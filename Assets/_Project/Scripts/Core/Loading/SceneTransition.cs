using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Project.Core.Loading;

[RequireComponent(typeof(Collider))]
public class SceneTransition : MonoBehaviour
{
    public enum TriggerMode
    {
        OnTouch,     // carrega ao encostar na zona
        OnInteract   // carrega ao apertar E dentro da zona
    }

    [Header("Destino")]
    [Tooltip("Nome exato da cena, igual ao que aparece no Build Profiles.")]
    [SerializeField] private string sceneName;

    [Header("Ativação")]
    [SerializeField] private TriggerMode mode = TriggerMode.OnTouch;
    [SerializeField] private string playerTag = "Player";

    [Header("Input (só no modo OnInteract)")]
    [Tooltip("Opcional: ação de interagir do seu Input System. Se vazio, usa a tecla E diretamente.")]
    [SerializeField] private InputActionReference interactAction;

    private bool playerInside;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        if (mode == TriggerMode.OnTouch)
        {
            LoadScene();
        }
        else
        {
            playerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        playerInside = false;
    }

    private void Update()
    {
        if (mode != TriggerMode.OnInteract || !playerInside) return;

        if (InteractPressed())
        {
            LoadScene();
        }
    }

    private bool InteractPressed()
    {
        if (interactAction != null && interactAction.action != null)
        {
            return interactAction.action.WasPressedThisFrame();
        }

        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
    }

    private void LoadScene()
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError($"[SceneTransition] '{name}' está sem o nome da cena de destino.", this);
            return;
        }

        if (LoadingManager.Instance != null)
        {
            // O próprio LoadingManager ignora chamadas durante um carregamento em andamento
            LoadingManager.Instance.LoadScene(sceneName);
        }
        else
        {
            // Só acontece ao testar a cena direto no Editor, sem a Bootstrap
            Debug.LogWarning("[SceneTransition] LoadingManager não encontrado, usando SceneManager direto.");
            SceneManager.LoadScene(sceneName);
        }
    }
}