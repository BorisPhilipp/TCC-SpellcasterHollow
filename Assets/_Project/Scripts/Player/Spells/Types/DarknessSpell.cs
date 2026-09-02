using UnityEngine;

// Feitiço de Escuridão: cria uma área que cresce gradualmente, puxa
// inimigos para o centro e causa dano periódico, dissipando após uma
// duração configurável. Segue o mesmo padrão de área auxiliar já usado em
// AOESpell.cs (DoTArea/PersistentArea), com crescimento e atração.
public class DarknessSpell : Spell
{
    [Header("Escuridão - Posicionamento")]
    public float maxCastRange = 30f;
    public LayerMask groundLayer;

    [Header("Escuridão - Área")]
    public float initialSize = 0.5f;
    public float maxSize = 4f;
    public float growthSpeed = 2f;
    public float pullForce = 5f;
    public float radius = 6f;

    [Header("Escuridão - Dano")]
    public float tickInterval = 0.5f;
    public float duration = 6f;

    [Header("Escuridão - Visual")]
    public GameObject blackHolePrefab;

    public override void Cast()
    {
        if (!CanCast()) return;

        Vector3 targetPosition = FindTargetPosition();

        StartCooldown();
        PlayCastEffect();

        GameObject areaObject = blackHolePrefab != null
            ? Instantiate(blackHolePrefab, targetPosition, Quaternion.identity)
            : new GameObject("BlackHoleArea");

        areaObject.transform.position = targetPosition;

        BlackHoleArea area = areaObject.GetComponent<BlackHoleArea>();
        if (area == null)
        {
            area = areaObject.AddComponent<BlackHoleArea>();
        }

        area.Initialize(initialSize, maxSize, growthSpeed, pullForce, radius,
            baseDamage, damageType, tickInterval, duration);
    }

    private Vector3 FindTargetPosition()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, maxCastRange, groundLayer))
        {
            return hit.point;
        }

        return playerCamera.transform.position + playerCamera.transform.forward * maxCastRange;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}

// Componente auxiliar que controla uma instância ativa do buraco negro:
// crescimento gradual, atração de inimigos e dano periódico. Vive de
// forma independente do feitiço que o criou.
public class BlackHoleArea : MonoBehaviour
{
    private float currentSize;
    private float maxSize;
    private float growthSpeed;
    private float pullForce;
    private float radius;
    private float damage;
    private Spell.DamageType damageType;
    private float tickInterval;
    private float duration;

    private float elapsedTime;
    private float tickTimer;

    public void Initialize(float initial, float max, float growth, float pull, float rad,
        float dmg, Spell.DamageType type, float tick, float dur)
    {
        currentSize = initial;
        maxSize = max;
        growthSpeed = growth;
        pullForce = pull;
        radius = rad;
        damage = dmg;
        damageType = type;
        tickInterval = tick;
        duration = dur;

        elapsedTime = 0f;
        tickTimer = 0f;

        transform.localScale = Vector3.one * currentSize;
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;

        GrowArea();
        PullNearbyEnemies();
        HandleDamageTick();

        if (elapsedTime >= duration)
        {
            Destroy(gameObject);
        }
    }

    private void GrowArea()
    {
        if (currentSize >= maxSize) return;

        currentSize = Mathf.Min(maxSize, currentSize + growthSpeed * Time.deltaTime);
        transform.localScale = Vector3.one * currentSize;
    }

    private void PullNearbyEnemies()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider col in hits)
        {
            if (!col.CompareTag("Enemy")) continue;

            Vector3 direction = transform.position - col.transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.01f) continue;

            EnemyMovement movement = col.GetComponent<EnemyMovement>();
            if (movement != null && !movement.IsBeingKnockedBack)
            {
                // Reaproveita o mecanismo de knockback como um "puxão"
                // contínuo: pequenos empurrões na direção do centro,
                // reaplicados a cada frame enquanto o inimigo estiver no raio.
                movement.ApplyKnockback(direction.normalized, pullForce * Time.deltaTime, 0.1f);
            }
        }
    }

    private void HandleDamageTick()
    {
        tickTimer += Time.deltaTime;
        if (tickTimer < tickInterval) return;
        tickTimer = 0f;

        Collider[] hits = Physics.OverlapSphere(transform.position, radius);

        foreach (Collider col in hits)
        {
            if (!col.CompareTag("Enemy")) continue;

            EnemyHealth enemyHealth = col.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage, damageType);
            }
        }
    }
}