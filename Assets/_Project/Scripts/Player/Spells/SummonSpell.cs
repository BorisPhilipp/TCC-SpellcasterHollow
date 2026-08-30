using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Feitiço que invoca criaturas ou objetos para auxiliar o jogador
/// </summary>
public class SummonSpell : Spell
{
    [Header("Configurações de Invocação")]
    public GameObject summonPrefab;
    public int maxSummons = 3;
    public float summonDuration = 20f; // 0 = permanente
    public float summonRange = 5f;

    [Header("Comportamento da Invocação")]
    public SummonBehavior behaviorType;
    public bool followPlayer = true;
    public float followDistance = 3f;

    [Header("Combate e Movimento da Invocação")]
    [Tooltip("Distância em que a invocação consegue atacar um inimigo")]
    public float attackRange = 10f;
    [Tooltip("Tempo mínimo entre ataques da invocação")]
    public float attackCooldown = 1f;
    public float moveSpeed = 5f;
    public float rotationSpeed = 5f;

    public enum SummonBehavior
    {
        Stationary,  // Fica parado onde foi invocado
        Aggressive,  // Ataca inimigos próximos
        Defensive,   // Protege o jogador
        Orbital      // Orbita ao redor do jogador
    }

    private readonly List<GameObject> activeSummons = new List<GameObject>();

    public override void Cast()
    {
        if (!CanCast()) return;
        if (summonPrefab == null)
        {
            Debug.LogWarning($"[SummonSpell] '{spellName}' não tem summonPrefab configurado.");
            return;
        }

        // Remove summons mortos da lista
        activeSummons.RemoveAll(s => s == null);

        // Verifica limite de summons
        if (activeSummons.Count >= maxSummons)
        {
            // Remove o summon mais antigo
            if (activeSummons[0] != null)
            {
                Destroy(activeSummons[0]);
            }
            activeSummons.RemoveAt(0);
        }

        StartCooldown();
        PlayCastEffect();

        // Calcula posição de invocação
        Vector3 summonPosition = CalculateSummonPosition();

        // Cria a invocação
        GameObject summon = Instantiate(summonPrefab, summonPosition, Quaternion.identity);
        activeSummons.Add(summon);

        // Configura comportamento
        SummonedCreature creature = summon.GetComponent<SummonedCreature>();
        if (creature == null)
        {
            creature = summon.AddComponent<SummonedCreature>();
        }

        creature.Initialize(
            caster.transform,
            behaviorType,
            summonDuration,
            baseDamage,
            damageType,
            followPlayer,
            followDistance,
            attackRange,
            attackCooldown,
            moveSpeed,
            rotationSpeed
        );
    }

    /// <summary>
    /// Calcula onde invocar a criatura
    /// </summary>
    private Vector3 CalculateSummonPosition()
    {
        Vector3 forward = playerCamera.transform.forward;
        forward.y = 0;
        forward.Normalize();

        Vector3 position = caster.transform.position + forward * summonRange;

        // Raycast para o chão
        RaycastHit hit;
        if (Physics.Raycast(position + Vector3.up * 5f, Vector3.down, out hit, 10f))
        {
            position.y = hit.point.y;
        }

        return position;
    }

    /// <summary>
    /// Destroi todas as invocações ativas
    /// </summary>
    public void DismissAllSummons()
    {
        foreach (GameObject summon in activeSummons)
        {
            if (summon != null)
            {
                Destroy(summon);
            }
        }
        activeSummons.Clear();
    }
}

/// <summary>
/// Componente para controlar uma criatura invocada
/// </summary>
public class SummonedCreature : MonoBehaviour
{
    private Transform owner;
    private SummonSpell.SummonBehavior behavior;
    private float lifetime;
    private float damage;
    private Spell.DamageType damageType;
    private bool shouldFollow;
    private float followDistance;

    [Header("Combate")]
    public float attackRange = 10f;
    public float attackCooldown = 1f;
    private float attackTimer = 0f;

    [Header("Movimento")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 5f;

    private Transform currentTarget;
    private Vector3 orbitAngle;

    /// <summary>
    /// Inicializa a criatura invocada. Os parâmetros de combate/movimento vêm diretamente
    /// do SummonSpell que a invocou, para que cada tipo de invocação possa ter seus próprios valores
    /// (antes ficavam presos nos valores padrão do componente, ignorando o que era configurado no feitiço).
    /// </summary>
    public void Initialize(Transform ownerTransform, SummonSpell.SummonBehavior behaviorType,
                          float duration, float dmg, Spell.DamageType type,
                          bool follow, float followDist,
                          float atkRange, float atkCooldown, float moveSpd, float rotSpeed)
    {
        owner = ownerTransform;
        behavior = behaviorType;
        lifetime = duration;
        damage = dmg;
        damageType = type;
        shouldFollow = follow;
        followDistance = followDist;

        attackRange = atkRange;
        attackCooldown = atkCooldown;
        moveSpeed = moveSpd;
        rotationSpeed = rotSpeed;

        orbitAngle = Random.insideUnitSphere;

        if (lifetime > 0)
        {
            Destroy(gameObject, lifetime);
        }
    }

    private void Update()
    {
        if (owner == null)
        {
            Destroy(gameObject);
            return;
        }

        attackTimer -= Time.deltaTime;

        switch (behavior)
        {
            case SummonSpell.SummonBehavior.Stationary:
                UpdateStationary();
                break;
            case SummonSpell.SummonBehavior.Aggressive:
                UpdateAggressive();
                break;
            case SummonSpell.SummonBehavior.Defensive:
                UpdateDefensive();
                break;
            case SummonSpell.SummonBehavior.Orbital:
                UpdateOrbital();
                break;
        }
    }

    private void UpdateStationary()
    {
        FindAndAttackNearbyEnemies();
    }

    private void UpdateAggressive()
    {
        if (currentTarget == null || !IsTargetValid(currentTarget))
        {
            FindNearestEnemy();
        }

        if (currentTarget != null)
        {
            MoveTowardsTarget(currentTarget.position);
            LookAtTarget(currentTarget.position);

            if (Vector3.Distance(transform.position, currentTarget.position) <= attackRange)
            {
                AttackTarget(currentTarget.gameObject);
            }
        }
        else if (shouldFollow)
        {
            FollowOwner();
        }
    }

    private void UpdateDefensive()
    {
        // Fica próximo ao dono e ataca inimigos que se aproximam
        if (shouldFollow)
        {
            FollowOwner();
        }

        FindAndAttackNearbyEnemies();
    }

    private void UpdateOrbital()
    {
        // Orbita ao redor do dono
        if (owner != null)
        {
            orbitAngle += Vector3.up * Time.deltaTime * 50f;
            Vector3 offset = Quaternion.Euler(orbitAngle) * (Vector3.forward * followDistance);
            Vector3 targetPosition = owner.position + offset;

            transform.position = Vector3.Lerp(transform.position, targetPosition, moveSpeed * Time.deltaTime);

            // Ataca inimigos próximos
            FindAndAttackNearbyEnemies();
        }
    }

    private void FollowOwner()
    {
        if (owner == null) return;

        float distance = Vector3.Distance(transform.position, owner.position);

        if (distance > followDistance)
        {
            MoveTowardsTarget(owner.position);
        }
    }

    private void MoveTowardsTarget(Vector3 targetPosition)
    {
        Vector3 direction = (targetPosition - transform.position).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;
    }

    private void LookAtTarget(Vector3 targetPosition)
    {
        Vector3 direction = (targetPosition - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    private void FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float closestDistance = Mathf.Infinity;
        Transform closest = null;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance < closestDistance && distance <= attackRange * 2f)
            {
                closestDistance = distance;
                closest = enemy.transform;
            }
        }

        currentTarget = closest;
    }

    private void FindAndAttackNearbyEnemies()
    {
        Collider[] nearbyEnemies = Physics.OverlapSphere(transform.position, attackRange);

        foreach (Collider col in nearbyEnemies)
        {
            if (col.CompareTag("Enemy"))
            {
                AttackTarget(col.gameObject);
                break; // Ataca apenas um por vez
            }
        }
    }

    private void AttackTarget(GameObject target)
    {
        if (attackTimer > 0) return;

        EnemyHealth enemyHealth = target.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage, damageType);
            attackTimer = attackCooldown;

            // Adicionar efeito visual de ataque aqui
        }
    }

    private bool IsTargetValid(Transform target)
    {
        return target != null && target.gameObject.activeSelf;
    }
}