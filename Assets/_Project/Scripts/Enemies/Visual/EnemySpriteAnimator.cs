using UnityEngine;

// Controla a animação 2D do inimigo trocando os sprites manualmente
// (flipbook), sem depender do Animator Controller do Unity. Escolhe entre
// Idle e as 4 direções de Walk (Sul/Norte/Leste/Oeste) com base na
// velocidade atual (via IEnemyMovable) e no ângulo entre o movimento do
// inimigo e a câmera. O Attack interrompe esse fluxo temporariamente,
// tocando uma vez e retornando ao estado normal.
//
// Sul  = inimigo andando em direção à câmera/jogador
// Norte = inimigo andando se afastando da câmera/jogador
// Leste/Oeste = inimigo andando de perfil
[RequireComponent(typeof(SpriteRenderer))]
public class EnemySpriteAnimator : MonoBehaviour
{
    [Header("Referência")]
    [Tooltip("Se vazio, pega o SpriteRenderer deste próprio GameObject.")]
    public SpriteRenderer spriteRenderer;

    [Header("Animação - Idle")]
    public Sprite[] idleFrames;
    public float idleFrameRate = 6f;

    [Header("Animação - Walk")]
    [Tooltip("Andando em direção à câmera/jogador.")]
    public Sprite[] walkSouthFrames;
    [Tooltip("Andando se afastando da câmera/jogador.")]
    public Sprite[] walkNorthFrames;
    [Tooltip("Andando de perfil para a direita (na tela).")]
    public Sprite[] walkEastFrames;
    [Tooltip("Andando de perfil para a esquerda (na tela).")]
    public Sprite[] walkWestFrames;
    public float walkFrameRate = 10f;

    [Header("Animação - Attack")]
    [Tooltip("Tocada uma única vez quando EnemyAttack dispara onAttack. Depois volta para Idle/Walk.")]
    public Sprite[] attackFrames;
    public float attackFrameRate = 12f;

    [Header("Detecção de movimento")]
    [Tooltip("Velocidade mínima (m/s) para considerar que o inimigo está andando.")]
    public float movementThreshold = 0.15f;

    private IEnemyMovable movable;
    private EnemyAttack attack;
    private Camera mainCamera;

    private Sprite[] currentClip;
    private int currentFrame;
    private float frameTimer;
    private float currentFrameRate;
    private bool isAttacking;

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        // Busca as interfaces/componentes no próprio objeto ou nos pais (o
        // Visual costuma ser filho do GameObject que tem EnemyMovement e
        // EnemyAttack).
        movable = GetComponentInParent<IEnemyMovable>();
        attack = GetComponentInParent<EnemyAttack>();

        if (attack != null)
        {
            attack.onAttack.AddListener(PlayAttack);
        }
    }

    private void OnDestroy()
    {
        if (attack != null)
        {
            attack.onAttack.RemoveListener(PlayAttack);
        }
    }

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (isAttacking)
        {
            AdvanceAttackFrame();
            return;
        }

        Vector3 velocity = movable != null ? movable.Velocity : Vector3.zero;
        velocity.y = 0f;
        bool isMoving = velocity.magnitude > movementThreshold;

        Sprite[] targetClip;
        float targetRate;

        if (isMoving && (walkSouthFrames != null && walkSouthFrames.Length > 0))
        {
            targetClip = GetDirectionalClip(velocity);
            targetRate = walkFrameRate;
        }
        else
        {
            targetClip = idleFrames;
            targetRate = idleFrameRate;
        }

        if (targetClip != currentClip)
        {
            currentClip = targetClip;
            currentFrame = 0;
            frameTimer = 0f;
        }
        currentFrameRate = targetRate;

        AdvanceFrame();
    }

    // Chamado pelo EnemyAttack.onAttack (inscrito automaticamente no Awake).
    public void PlayAttack()
    {
        if (attackFrames == null || attackFrames.Length == 0) return;

        isAttacking = true;
        currentFrame = 0;
        frameTimer = 0f;
        spriteRenderer.sprite = attackFrames[0];
    }

    private Sprite[] GetDirectionalClip(Vector3 velocity)
    {
        if (mainCamera == null || velocity.sqrMagnitude < 0.0001f)
        {
            return walkSouthFrames;
        }

        Vector3 toCamera = mainCamera.transform.position - transform.position;
        toCamera.y = 0f;

        if (toCamera.sqrMagnitude < 0.0001f)
        {
            return walkSouthFrames;
        }

        // angle = 0 -> andando reto em direção à câmera (Sul)
        // angle = ±180 -> andando reto se afastando da câmera (Norte)
        // angle = +90 / -90 -> perfil (Leste/Oeste)
        float angle = Vector3.SignedAngle(toCamera.normalized, velocity.normalized, Vector3.up);
        float abs = Mathf.Abs(angle);

        if (abs <= 45f) return walkSouthFrames;
        if (abs >= 135f) return walkNorthFrames;

        // Se Leste e Oeste saírem trocados no teste, inverta esta condição.
        return angle > 0f ? walkEastFrames : walkWestFrames;
    }

    private void AdvanceFrame()
    {
        if (currentClip == null || currentClip.Length == 0 || spriteRenderer == null) return;

        frameTimer += Time.deltaTime;
        float frameDuration = 1f / Mathf.Max(currentFrameRate, 0.01f);

        if (frameTimer >= frameDuration)
        {
            frameTimer -= frameDuration;
            currentFrame = (currentFrame + 1) % currentClip.Length;
        }

        spriteRenderer.sprite = currentClip[currentFrame];
    }

    // Igual ao AdvanceFrame, mas NÃO faz loop: ao chegar no último frame,
    // encerra o estado de ataque e devolve o controle para Idle/Walk.
    private void AdvanceAttackFrame()
    {
        if (attackFrames == null || attackFrames.Length == 0 || spriteRenderer == null)
        {
            isAttacking = false;
            return;
        }

        frameTimer += Time.deltaTime;
        float frameDuration = 1f / Mathf.Max(attackFrameRate, 0.01f);

        if (frameTimer >= frameDuration)
        {
            frameTimer -= frameDuration;
            currentFrame++;

            if (currentFrame >= attackFrames.Length)
            {
                isAttacking = false;
                currentClip = null; // força reavaliação de Idle/Walk no próximo Update
                currentFrame = 0;
                return;
            }
        }

        spriteRenderer.sprite = attackFrames[currentFrame];
    }
}