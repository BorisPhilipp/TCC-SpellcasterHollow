using System;
using UnityEngine;
using TMPro;

namespace Project.UI.Global
{
    /// <summary>
    /// Diálogo de confirmação global e único, vivendo dentro do GameSystems.
    /// Qualquer script pode chamar ConfirmationDialogController.Instance.Show(...)
    /// passando uma mensagem e callbacks - o diálogo não sabe o que está
    /// sendo confirmado, apenas mostra a pergunta e reporta a escolha.
    /// </summary>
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

        /// <summary>
        /// Exibe o diálogo com a mensagem informada. onCancel é opcional -
        /// se omitido, cancelar apenas fecha o diálogo sem efeito colateral.
        /// </summary>
        public void Show(string message, Action onConfirm, Action onCancel = null)
        {
            messageText.text = message;
            _onConfirm = onConfirm;
            _onCancel = onCancel;

            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
        }

        /// <summary>Ligado ao ConfirmButton no Inspector.</summary>
        public void Confirm()
        {
            Close();
            _onConfirm?.Invoke();
            ClearCallbacks();
        }

        /// <summary>Ligado ao CancelButton no Inspector.</summary>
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