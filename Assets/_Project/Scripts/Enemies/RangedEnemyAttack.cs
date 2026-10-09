using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Ataque à distância: dispara um projétil de energia após um curto
// preparo (pose de conjuração). Implementa IEnemyAttack, então o
// EnemyAIController o usa igual ao ataque corpo a corpo.
public class RangedEnemyAttack : MonoBehaviour, IEnemyAttack
{
    [Header("Ataque")]
    public float attackRange = 10f;
    public float damage = 8f;
    public float attackCooldown = 2f;

    [Header("Projétil")]
    public GameObject projectilePrefab;
    public Transform projectileSpawnPoint;
    public float projectileSpeed = 12f;
    public float projectileLifetime = 5f;
    [Tooltip("Tempo entre a pose de conjuração aparecer e o projétil sair. Use 1 / Attack Frame Rate do EnemySpriteAnimator.")]
    public float windUpTime = 0.4f;

    [Header("Eventos")]
    [Tooltip("Disparado no início do ataque. O EnemySpriteAnimator se inscreve aqui para mostrar a pose.")]
    public UnityEvent onAttack;

    [Header("Áudio")]
    public AudioClip attackSound;

    private float cooldownTimer;

    public float AttackRange => attackRange;

    private void Update()
    {
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;
    }

    public bool CanAttack()
    {
        return cooldownTimer <= 0f;
    }

    public void Attack(PlayerHealth target)
    {
        if (!CanAttack() || target == null) return;

        cooldownTimer = attackCooldown;
        onAttack?.Invoke();

        if (attackSound != null)
        {
            AudioManager.Instance?.PlaySFX(attackSound, transform.position);
        }

        StartCoroutine(FireAfterWindUp(target));
    }

    private IEnumerator FireAfterWindUp(PlayerHealth target)
    {
        yield return new WaitForSeconds(windUpTime);

        if (target == null || projectilePrefab == null) yield break;

        Vector3 spawnPos = projectileSpawnPoint != null ? projectileSpawnPoint.position : transform.position;
        Vector3 direction = (target.transform.position - spawnPos).normalized;

        GameObject projectileObj = Instantiate(projectilePrefab, spawnPos, Quaternion.LookRotation(direction));
        EnemyProjectile projectile = projectileObj.GetComponent<EnemyProjectile>();
        if (projectile == null) projectile = projectileObj.AddComponent<EnemyProjectile>();

        projectile.Initialize(direction, damage, projectileSpeed, projectileLifetime);
    }
}