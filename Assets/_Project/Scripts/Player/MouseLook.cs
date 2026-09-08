using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Header("Configurações de visualização com mouse")]
    public float mouseSensitivity = 100f;
    public Transform playerBody;

    [Header("Input")]
    [SerializeField] private InputHandler inputHandler;

    private const string PREF_SENSITIVITY = "mouse_sensitivity";

    float xRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        mouseSensitivity = PlayerPrefs.GetFloat(PREF_SENSITIVITY, mouseSensitivity);
    }

    void Update()
    {
        Vector2 look = inputHandler != null ? inputHandler.LookInput : Vector2.zero;
        float mouseX = look.x * mouseSensitivity * Time.deltaTime;
        float mouseY = look.y * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);
    }
    
    public void SetSensitivity(float value)
    {
        mouseSensitivity = value;
        PlayerPrefs.SetFloat(PREF_SENSITIVITY, value);
    }
}