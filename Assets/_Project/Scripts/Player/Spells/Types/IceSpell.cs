using UnityEngine;

// Feitiço de Gelo: projétil que causa pouco dano e aplica lentidão
// temporária no inimigo atingido. Reaproveita toda a lógica de disparo de
// ProjectileSpell, apenas anexando um efeito de status ao projétil através
// do hook OnProjectileConfigured - sem duplicar código de spawn.
public class IceSpell : ProjectileSpell
{
    [Header("Gelo - Efeito de Lentidão")]
    [Range(0f, 1f)] public float slowMultiplier = 0.5f;
    public float slowDuration = 3f;

    protected override void OnProjectileConfigured(SpellProjectile projectile)
    {
        projectile.SetOnHitEnemyCallback(ApplySlowToEnemy);
    }

    private void ApplySlowToEnemy(GameObject enemy)
    {
        EnemyMovement movement = enemy.GetComponent<EnemyMovement>();
        if (movement != null)
        {
            movement.ApplySlow(slowMultiplier, slowDuration);
        }
    }
}