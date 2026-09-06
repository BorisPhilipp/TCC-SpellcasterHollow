using UnityEngine;

// Mantém o sprite sempre de frente para a câmera (estilo Doom/Heretic).
// Deve ficar em um GameObject FILHO do inimigo (ex: "Visual"), nunca na
// raiz, para não competir com a rotação que o EnemyAIController usa em
// FaceTarget() durante o ataque.
public class EnemyBillboard : MonoBehaviour
{
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null) return;
        }

        // Olha para a câmera, mas zera pitch/roll para o sprite não inclinar.
        transform.LookAt(mainCamera.transform);
        transform.eulerAngles = new Vector3(0f, transform.eulerAngles.y, 0f);
    }
}