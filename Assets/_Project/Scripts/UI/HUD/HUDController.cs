using UnityEngine;

// Container do HUD de gameplay. Permite mostrar/esconder o HUD inteiro
// (ex: cutscenes, tela de morte) sem que cada elemento (crosshair, vida,
// mana, feitiços) precise saber disso individualmente.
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