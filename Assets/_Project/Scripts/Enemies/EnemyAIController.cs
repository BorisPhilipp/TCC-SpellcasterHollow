using UnityEngine;
using UnityEngine.AI;

// Percepção e máquina de estados do inimigo: detecta o jogador, decide
// entre perseguir, atacar ou recuar, e delega a execução para
// EnemyMovement e para qualquer IEnemyAttack (corpo a corpo ou à distância).
[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(EnemyHealth))]
public class EnemyAIController : MonoBehaviour
{
    private enum State { Idle, Chase, Attack, Retreat }

    [Header("Percepção")]
    public float detectionRange = 12f;

    [Header("Manter Distância (inimigos à distância)")]
    [Tooltip("Se marcado, o inimigo recua quando o jogador chega perto demais. Deixe desmarcado em inimigos corpo a corpo.")]
    public bool maintainDistance = false;
    [Tooltip("Abaixo desta distância o inimigo recua. Deve ser MENOR que o Attack Range do ataque.")]
    public float minDistance = 4f;
    [Tooltip("Quanto o inimigo tenta se afastar a cada decisão de recuo.")]
    public float retreatStep = 4f;

    [Header("Atualização")]
    [Tooltip("Intervalo entre reavaliações de estado, para evitar checagens pesadas todo frame.")]
    public float decisionInterval = 0.2f;

    private EnemyMovement movement;
    private IEnemyAttack attack;
    private EnemyHealth health;

    private Transform playerTransform;
    private PlayerHealth playerHealth;

    private State currentState = State.Idle;
    private Vector3 retreatPoint;
    private float decisionTimer = 0f;
    private bool isDead = false;

    private void Awake()
    {
        movement = GetComponent<EnemyMovement>();
        health = GetComponent<EnemyHealth>();
        attack = GetComponent<IEnemyAttack>();

        if (attack == null)
        {
            Debug.LogError($"[EnemyAIController] '{name}' não tem nenhum componente IEnemyAttack (EnemyAttack ou RangedEnemyAttack).");
            enabled = false;
        }
    }

    private void Start()
    {
        // Busca o jogador uma única vez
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

        if (maintainDistance && distance < minDistance)
        {
            // Se não houver para onde recuar (encurralado), ele para e atira.
            currentState = TryGetRetreatPoint(distance) ? State.Retreat : State.Attack;
        }
        else if (distance <= attack.AttackRange)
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

            case State.Retreat:
                movement.MoveTo(retreatPoint);
                break;
        }
    }

    // Calcula (uma vez por decisão, não por frame) um ponto no NavMesh na
    // direção oposta ao jogador. Só aceita o ponto se ele realmente for
    // mais longe do jogador que a posição atual.
    private bool TryGetRetreatPoint(float currentDistance)
    {
        Vector3 away = transform.position - playerTransform.position;
        away.y = 0f;

        if (away.sqrMagnitude < 0.001f)
        {
            away = -transform.forward;
        }

        Vector3 candidate = transform.position + away.normalized * retreatStep;

        if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, retreatStep * 0.5f, NavMesh.AllAreas))
        {
            float newDistance = Vector3.Distance(hit.position, playerTransform.position);
            if (newDistance > currentDistance + 0.5f)
            {
                retreatPoint = hit.position;
                return true;
            }
        }

        return false;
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