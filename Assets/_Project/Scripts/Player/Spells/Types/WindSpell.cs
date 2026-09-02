using UnityEngine;

// Feitiço de Vento: empurra inimigos para longe do jogador dentro de uma
// área frontal em cone, causando pouco ou nenhum dano. Objetivo principal
// é controle de espaço.
public class WindSpell : Spell
{
    [Header("Vento - Empurrão")]
    public float pushForce = 8f;
    public float pushRadius = 6f;
    [Range(0f, 180f)] public float pushAngle = 90f;
    public float knockbackDuration = 0.3f;
    public LayerMask hitLayers;

    public override void Cast()
    {
        if (!CanCast()) return;

        StartCooldown();
        PlayCastEffect();

        PushEnemiesInFront();
    }

    private void PushEnemiesInFront()
    {
        Vector3 origin = playerCamera.transform.position;
        Vector3 forward = playerCamera.transform.forward;

        Collider[] hits = Physics.OverlapSphere(origin, pushRadius, hitLayers);

        foreach (Collider col in hits)
        {
            if (!col.CompareTag("Enemy")) continue;

            Vector3 toTargetFlat = col.transform.position - origin;
            toTargetFlat.y = 0f;

            if (toTargetFlat.sqrMagnitude < 0.01f) continue;
            if (Vector3.Angle(forward, toTargetFlat.normalized) > pushAngle * 0.5f) continue;

            if (baseDamage > 0f)
            {
                EnemyHealth enemyHealth = col.GetComponent<EnemyHealth>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(baseDamage, damageType);
                }
            }

            EnemyMovement movement = col.GetComponent<EnemyMovement>();
            if (movement != null)
            {
                movement.ApplyKnockback(toTargetFlat.normalized, pushForce, knockbackDuration);
            }

            PlayHitEffect(col.transform.position, Quaternion.identity);
        }
    }
}