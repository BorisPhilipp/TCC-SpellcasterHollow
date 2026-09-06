using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Controla a movimentação do inimigo via NavMeshAgent, incluindo efeitos
// temporários (lentidão, empurrão) aplicados por feitiços. Não sabe nada
// sobre dano ou vida - isso é responsabilidade do EnemyHealth.
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour, IEnemyMovable
{
    [Header("Movimento")]
    [Tooltip("Velocidade base do inimigo, antes de qualquer efeito de lentidão.")]
    public float baseSpeed = 3.5f;

    private NavMeshAgent agent;
    private Coroutine slowRoutine;
    private Coroutine knockbackRoutine;
    private float currentSpeedMultiplier = 1f;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = baseSpeed;
    }

    public void Stop() // para o movimento do inimigo.
    {
        if (agent.enabled && agent.isOnNavMesh)
        {
            agent.ResetPath();
        }
    }

    /// <summary>Move o inimigo até um destino, respeitando o multiplicador de velocidade atual.</summary>
    public void MoveTo(Vector3 destination)
    {
        if (!agent.enabled || knockbackRoutine != null) return; // durante knockback, ignora comandos de movimento
        agent.SetDestination(destination);
    }

    /// <summary>
    /// Reduz a velocidade do inimigo por um tempo determinado.
    /// multiplier = 0.5 significa metade da velocidade normal.
    /// Chamadas repetidas reiniciam a duração (não acumulam multiplicadores).
    /// </summary>
    public void ApplySlow(float multiplier, float duration)
    {
        if (slowRoutine != null)
        {
            StopCoroutine(slowRoutine);
        }

        slowRoutine = StartCoroutine(SlowRoutine(multiplier, duration));
    }

    private IEnumerator SlowRoutine(float multiplier, float duration)
    {
        currentSpeedMultiplier = Mathf.Clamp01(multiplier);
        agent.speed = baseSpeed * currentSpeedMultiplier;

        yield return new WaitForSeconds(duration);

        currentSpeedMultiplier = 1f;
        agent.speed = baseSpeed;
        slowRoutine = null;
    }
    
    // force = distância total percorrida durante o knockback. (desliga o navmesh, senão a fisica não funciona)
    public void ApplyKnockback(Vector3 direction, float force, float duration)
    {
        if (knockbackRoutine != null)
        {
            StopCoroutine(knockbackRoutine);
        }

        knockbackRoutine = StartCoroutine(KnockbackRoutine(direction.normalized, force, duration));
    }

    private IEnumerator KnockbackRoutine(Vector3 direction, float force, float duration)
    {
        agent.enabled = false;

        Vector3 startPosition = transform.position;
        Vector3 targetPosition = startPosition + direction * force;

        // Garante que o destino do knockback continua sobre o NavMesh,
        // evitando empurrar o inimigo para fora da área navegável.
        if (NavMesh.SamplePosition(targetPosition, out NavMeshHit hit, force, NavMesh.AllAreas))
        {
            targetPosition = hit.position;
        }

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(startPosition, targetPosition, t / duration);
            yield return null;
        }

        transform.position = targetPosition;

        agent.enabled = true;
        agent.Warp(targetPosition); // ressincroniza o Agent com a posição final
        knockbackRoutine = null;
    }

    public bool IsSlowed => currentSpeedMultiplier < 1f;
    public bool IsBeingKnockedBack => knockbackRoutine != null;

    // Exposto para o EnemySpriteAnimator decidir entre Idle/Walk e qual direção mostrar.
    public Vector3 Velocity => agent.velocity;
}