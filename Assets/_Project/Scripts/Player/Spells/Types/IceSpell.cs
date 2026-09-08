using UnityEngine;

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