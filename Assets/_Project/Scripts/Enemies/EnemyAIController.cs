using UnityEngine;

// Percepção e máquina de estados do inimigo: detecta o jogador, decide
// entre perseguir ou atacar, e delega a execução para EnemyMovement
// (locomoção) e EnemyAttack (dano). Não implementa lógica de movimento ou
// dano diretamente - apenas orquestra os dois.
[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(EnemyAttack))]
[RequireComponent(typeof(EnemyHealth))]
public class EnemyAIController : MonoBehaviour
{
    private enum State { Idle, Chase, Attack }

    [Header("Percepção")]
    public float detectionRange = 12f;

    [Header("Atualização")]
    [Tooltip("Intervalo entre reavaliações de estado, para evitar checagens pesadas todo frame.")]
    public float decisionInterval = 0.2f;

    private EnemyMovement movement;
    private EnemyAttack attack;
    private EnemyHealth health;

    private Transform playerTransform;
    private PlayerHealth playerHealth;

    private State currentState = State.Idle;
    private float decisionTimer = 0f;
    private bool isDead = false;

    private void Awake()
    {
        movement = GetComponent<EnemyMovement>();
        attack = GetComponent<EnemyAttack>();
        health = GetComponent<EnemyHealth>();
    }

    private void Start()
    {
        // Busca o jogador uma única vez (Start, não Update) - evita Find repetido.
        GameObject[] allPlayerTagged = GameObject.FindGameObjectsWithTag("Player");

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
            playerHealth = playerObject.GetComponent<PlayerHealth>();
        }
        else
        {
            Debug.LogWarning("[EnemyAIController] Nenhum objeto com tag 'Player' encontrado na cena.");
        }

        health.onDeath.AddListener(HandleDeath);
    }

    private void OnDestroy()
    {
        if (health != null)
        {
            health.onDeath.RemoveListener(HandleDeath);
        }
    }

    private void Update()
    {
        if (isDead || playerTransform == null) return;

        decisionTimer -= Time.deltaTime;
        if (decisionTimer <= 0f)
        {
            decisionTimer = decisionInterval;
            UpdateState();
        }

        ExecuteState();
    }

    private void UpdateState()
    {
        float distance = Vector3.Distance(transform.position, playerTransform.position);

        if (distance <= attack.AttackRange)
        {
            currentState = State.Attack;
        }
        else if (distance <= detectionRange)
        {
            currentState = State.Chase;
        }
        else
        {
            currentState = State.Idle;
        }
    }

    private void ExecuteState()
    {
        switch (currentState)
        {
            case State.Idle:
                movement.Stop();
                break;

            case State.Chase:
                movement.MoveTo(playerTransform.position);
                break;

            case State.Attack:
                movement.Stop();
                FaceTarget();
                if (attack.CanAttack())
                {
                    attack.Attack(playerHealth);
                }
                break;
        }
    }

    private void FaceTarget()
    {
        Vector3 direction = playerTransform.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    private void HandleDeath()
    {
        isDead = true;
        movement.Stop();
        enabled = false;
    }
}