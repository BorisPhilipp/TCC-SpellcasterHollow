using UnityEngine;
using Project.UI.Global;

namespace Project.Debugging
{
    // para validar o ConfirmationDialogController
    // funciona.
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