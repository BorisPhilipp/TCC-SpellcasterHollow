using UnityEngine;

public class Projectile : MonoBehaviour
{
    private float damage;
    private float speed;
    private float lifetime;

    public void Initialize(float spellDamage, float spellSpeed, float spellLifetime)
    {
        damage = spellDamage;
        speed = spellSpeed;
        lifetime = spellLifetime;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        // Implementar lógica de dano aqui
        // Exemplo: if (other.CompareTag("Enemy"))
        // {
        //     EnemyHealth enemy = other.GetComponent<EnemyHealth>();
        //     if (enemy != null)
        //     {
        //         enemy.TakeDamage(damage);
        //     }
        //     Destroy(gameObject); // Destruir projétil ao atingir inimigo
        // }
        // else if (!other.CompareTag("Player")) // Não colidir com o próprio jogador
        // {
        //     Destroy(gameObject); // Destruir projétil ao atingir outras coisas (paredes, etc.)
        // }

        // Por enquanto, apenas destruir o projétil ao colidir com qualquer coisa que não seja o jogador
        if (!other.CompareTag("Player"))
        {
            Debug.Log($"Projectile hit: {other.name}. Damage: {damage}");
            Destroy(gameObject);
        }
    }
}
