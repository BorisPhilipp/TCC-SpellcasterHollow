using UnityEngine;

public class MouseLook : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Configurações de visualização com mouse")]
    public float mouseSensitivity = 100f;
    public Transform playerBody;

    [Header("Input")]
    [SerializeField] private InputHandler inputHandler;

    float xRotation = 0f;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // "tranca" o mouse para o centro da tela e o esconde também
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 look = inputHandler != null ? inputHandler.LookInput : Vector2.zero;
        float mouseX = look.x * mouseSensitivity * Time.deltaTime;
        float mouseY = look.y * mouseSensitivity * Time.deltaTime;
        
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // limita o angulo de inclinação da camera (senão ela vira ao contrário, quem sabe sabe)
        
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);
    }
}