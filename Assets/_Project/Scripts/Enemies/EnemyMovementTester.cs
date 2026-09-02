using UnityEngine;

// TEMPORÁRIO - só para validar EnemyMovement antes de integrar com os feitiços.
public class EnemyMovementTester : MonoBehaviour
{
    public EnemyMovement targetEnemy;
    public Transform destination;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            targetEnemy.MoveTo(destination.position);
        }

        if (Input.GetKeyDown(KeyCode.K))
        {
            targetEnemy.ApplySlow(0.3f, 3f);
            Debug.Log("[Teste] Lentidão aplicada por 3s.");
        }

        if (Input.GetKeyDown(KeyCode.J))
        {
            Vector3 pushDirection = targetEnemy.transform.position - transform.position;
            targetEnemy.ApplyKnockback(pushDirection, 5f, 0.3f);
            Debug.Log("[Teste] Knockback aplicado.");
        }
    }
}