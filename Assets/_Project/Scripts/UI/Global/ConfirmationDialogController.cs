using System;
using UnityEngine;
using TMPro;
// controlador do sistema de confirmação de saida. (deseja sair? sim ou não.)
namespace Project.UI.Global
{
    public class ConfirmationDialogController : MonoBehaviour
    {
        public static ConfirmationDialogController Instance { get; private set; }

        [Header("UI")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TMP_Text messageText;

        private Action _onConfirm;
        private Action _onCancel;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Close();
        }
        

        public void Show(string message, Action onConfirm, Action onCancel = null)
        {
            messageText.text = message;
            _onConfirm = onConfirm;
            _onCancel = onCancel;

            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
        }
        
        public void Confirm()
        {
            Close();
            _onConfirm?.Invoke();
            ClearCallbacks();
        }

        public void Cancel()
        {
            Close();
            _onCancel?.Invoke();
            ClearCallbacks();
        }

        private void Close()
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }

        private void ClearCallbacks()
        {
            _onConfirm = null;
            _onCancel = null;
        }
    }
}