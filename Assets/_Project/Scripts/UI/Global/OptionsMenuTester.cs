using UnityEngine;
using Project.UI.Global;

namespace Project.Debugging
{
    /// <summary>
    /// Script TEMPORÁRIO só para validar o OptionsMenuController antes
    /// da integração com MainMenu/Pause. Remover depois da Etapa 3/4.
    /// </summary>
    public class OptionsMenuTester : MonoBehaviour
    {
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.O))
            {
                OptionsMenuController.Instance.Open();
            }

            if (Input.GetKeyDown(KeyCode.P))
            {
                OptionsMenuController.Instance.Close();
            }
        }
    }
}