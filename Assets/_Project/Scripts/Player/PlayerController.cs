using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movimento para o jogador WASD")]
    public float moveSpeed = 7.0f;  // valor padrão da velocidade do caminhar do jogador
    public float sprintSpeedMultiplier = 1.5f;  //corre mais rapido, multiplica o valor =
    public float jumpForce = 8.0f;  //valor padrão da altura do pulo
    public float gravity = 20.0f;   //valor padrão da gravidade
    public float airControl = 0.5f; //valor padrão para o controle enquanto o jogador estiver no ar.

    [Header("Input")]
    [SerializeField] private InputHandler inputHandler;

    private CharacterController controller;
    private Vector3 moveDirection = Vector3.zero;
    private Vector3 currentInput = Vector3.zero;
    private bool jumpRequested = false;
    //private bool isJumping = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (controller == null)
        {
            Debug.LogWarning("PlayerController: Requer um Componente CharacterController conectado!!!!");
            enabled = false;
        }
    }

    private void OnEnable()
    {
        if (inputHandler != null)
        {
            inputHandler.OnJumpPerformed += HandleJumpPerformed;
        }
    }

    private void OnDisable()
    {
        if (inputHandler != null)
        {
            inputHandler.OnJumpPerformed -= HandleJumpPerformed;
        }
    }

    private void HandleJumpPerformed()
    {
        jumpRequested = true;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 move = inputHandler != null ? inputHandler.MoveInput : Vector2.zero;
        float horizontal = move.x;
        float vertical = move.y;
        bool isSprinting = inputHandler != null && inputHandler.IsSprinting;

        if (controller.isGrounded) // permite o jogador a movimentar no ar, caso não esteja sendo detectado que esteja no chão
        {
            currentInput = transform.right * horizontal + transform.forward * vertical;
            currentInput.Normalize();
        }
        else
        {
            Vector3 airMove = transform.right * horizontal + transform.forward * vertical;
            airMove.Normalize();
            currentInput = Vector3.Lerp(currentInput, airMove, airControl * Time.deltaTime *5f);
        }
        
        float currentSpeed = moveSpeed;
        if (isSprinting)
        {
            currentSpeed *= sprintSpeedMultiplier;
        }
        
        Vector3 targetMove =  currentInput * currentSpeed;

        if (controller.isGrounded)
        {
            moveDirection.y = -gravity * Time.deltaTime;
            if (jumpRequested)
            {
                moveDirection.y = jumpForce;
            }
        }
        else
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        jumpRequested = false; // consumido a cada frame, evita pulo "acumulado" enquanto no ar

        moveDirection.x = targetMove.x ;
        moveDirection.z = targetMove.z ;
        
        //move o jogador
        controller.Move(moveDirection * Time.deltaTime);
    }
}