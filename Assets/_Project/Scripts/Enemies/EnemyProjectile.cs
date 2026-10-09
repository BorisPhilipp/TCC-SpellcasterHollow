using UnityEngine;

// Projétil de energia disparado por inimigos à distância (ex: Mago
// Corrupto). Mira no jogador no momento do disparo e aplica dano ao
// PlayerHealth. Espelha a estrutura de SpellProjectile, mas na direção
// inversa (inimigo -> jogador, tag "Player" em vez de "Enemy").
public class EnemyProjectile : MonoBehaviour
{
    private float damage;
    private float speed;
    private float lifetime;
    private Rigidbody rb;

    public void Initialize(Vector3 direction, float dmg, float spd, float life)
    {
        damage = dmg;
        speed = spd;
        lifetime = life;

        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>();

        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.linearVelocity = direction.normalized * speed;

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy")) return; // ignora outros inimigos

        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            playerHealth?.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}