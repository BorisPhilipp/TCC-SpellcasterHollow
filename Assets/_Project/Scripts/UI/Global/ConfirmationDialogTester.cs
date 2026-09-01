using UnityEngine;
using Project.UI.Global;

namespace Project.Debugging
{
    /// <summary>
    /// Script TEMPORÁRIO para validar o ConfirmationDialogController
    /// antes da integração com MainMenu/Pause. Remover depois da Etapa 3/4.
    /// </summary>
    public class ConfirmationDialogTester : MonoBehaviour
    {
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                ConfirmationDialogController.Instance.Show(
                    "Deseja desistir mesmo, feiticeiro?",
                    onConfirm: () => Debug.Log("[Teste] Confirmado!"),
                    onCancel: () => Debug.Log("[Teste] Cancelado.")
                );
            }
        }
    }
}