using UnityEngine;

// Executa o ataque corpo a corpo do inimigo: cooldown, dano, alcance.
// Não decide QUANDO atacar - isso é responsabilidade do EnemyAIController.
// Apenas expõe CanAttack() e Attack(), para serem chamados por quem
// controla o comportamento.
public class EnemyAttack : MonoBehaviour
{
    [Header("Ataque")]
    public float attackRange = 2f;
    public float damage = 10f;
    public float attackCooldown = 1.5f;

    [Header("Áudio")]
    public AudioClip attackSound;

    private float cooldownTimer = 0f;

    public float AttackRange => attackRange;

    private void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }
    }

    public bool CanAttack()
    {
        return cooldownTimer <= 0f;
    }

    public void Attack(PlayerHealth target)
    {
        if (!CanAttack() || target == null) return;

        target.TakeDamage(damage);
        cooldownTimer = attackCooldown;

        if (attackSound != null)
        {
            AudioManager.Instance?.PlaySFX(attackSound, transform.position);
        }
    }
}