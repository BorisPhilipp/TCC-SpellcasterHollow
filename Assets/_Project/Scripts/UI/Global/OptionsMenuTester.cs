using UnityEngine;
using Project.UI.Global;

namespace Project.Debugging
{
    // funciona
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