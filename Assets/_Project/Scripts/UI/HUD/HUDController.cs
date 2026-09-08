using UnityEngine;

// Container do HUD de gameplay.
public class HUDController : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;

    public void Show()
    {
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
    }

    public void Hide()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
    }
}