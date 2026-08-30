using UnityEngine;

/// <summary>
/// Feitiço que dispara um projétil com física
/// Exemplo: Bola de Fogo, Raio de Gelo, etc.
/// </summary>
public class ProjectileSpell : Spell
{
    [Header("Configurações do Projétil")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 20f;
    public float projectileLifetime = 5f;
    public bool useGravity = false;

    [Header("Área de Efeito")]
    public bool hasAOE = false;
    public float aoeRadius = 0f;

    [Header("Efeitos Adicionais")]
    public bool piercing = false; // projétil atravessa inimigos
    public int maxPierceTargets = 3;
    public bool homing = false; // projétil busca inimigos
    public float homingStrength = 5f;

    public override void Cast()
    {
        if (!CanCast()) return;
        if (projectilePrefab == null)
        {
            Debug.LogWarning($"[ProjectileSpell] '{spellName}' não tem projectilePrefab configurado.");
            return;
        }

        StartCooldown();
        PlayCastEffect();

        // Cria o projétil (via pool, quando disponível, para evitar Instantiate/Destroy constante)
        Vector3 spawnPosition = playerCamera.transform.position + playerCamera.transform.forward * 0.5f;
        GameObject projectile = VFXPoolManager.SpawnOrInstantiate(projectilePrefab, spawnPosition, playerCamera.transform.rotation);

        // Configura o componente do projétil
        SpellProjectile spellProj = projectile.GetComponent<SpellProjectile>();
        if (spellProj == null)
        {
            spellProj = projectile.AddComponent<SpellProjectile>();
        }

        spellProj.Initialize(
            baseDamage,
            damageType,
            projectileSpeed,
            projectileLifetime,
            useGravity,
            hasAOE,
            aoeRadius,
            hitEffect,
            hitSound,
            piercing,
            maxPierceTargets,
            homing,
            homingStrength
        );
    }
}

/// <summary>
/// Componente que controla o comportamento do projétil mágico.
/// Implementa IPoolable para poder ser reaproveitado pelo VFXPoolManager
/// em vez de ser destruído/instanciado a cada disparo.
/// </summary>
public class SpellProjectile : MonoBehaviour, IPoolable
{
    private float damage;
    private Spell.DamageType damageType;
    private float speed;
    private float lifetime;
    private bool hasAOE;
    private float aoeRadius;
    private GameObject hitEffectPrefab;
    private AudioClip hitSoundClip;
    private bool isPiercing;
    private int maxPierceTargets;
    private int currentPierceCount = 0;
    private bool isHoming;
    private float homingStrength;

    private Rigidbody rb;
    private Transform currentTarget;
    private Coroutine lifetimeRoutine;
    private const string ENEMY_TAG = "Enemy";

    public void Initialize(float dmg, Spell.DamageType type, float spd, float life, bool gravity,
                          bool aoe, float aoeRad, GameObject hitEffect, AudioClip hitSound,
                          bool piercing, int maxPierce, bool homing, float homingStr)
    {
        damage = dmg;
        damageType = type;
        speed = spd;
        lifetime = life;
        hasAOE = aoe;
        aoeRadius = aoeRad;
        hitEffectPrefab = hitEffect;
        hitSoundClip = hitSound;
        isPiercing = piercing;
        maxPierceTargets = maxPierce;
        currentPierceCount = 0;
        isHoming = homing;
        homingStrength = homingStr;
        currentTarget = null;

        // Configura Rigidbody
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        rb.useGravity = gravity;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.linearVelocity = transform.forward * speed;

        // Autodestrói/despawna após o tempo de vida
        if (lifetimeRoutine != null) StopCoroutine(lifetimeRoutine);
        lifetimeRoutine = StartCoroutine(DespawnAfterLifetime());

        // Se for homing, encontra o alvo mais próximo
        if (isHoming)
        {
            FindNearestEnemy();
        }
    }

    private System.Collections.IEnumerator DespawnAfterLifetime()
    {
        yield return new WaitForSeconds(lifetime);
        Despawn();
    }

    private void FixedUpdate()
    {
        if (isHoming && currentTarget != null)
        {
            Vector3 direction = (currentTarget.position - transform.position).normalized;
            rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, direction * speed, homingStrength * Time.fixedDeltaTime);
            transform.forward = rb.linearVelocity.normalized;
        }
    }

    private void FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(ENEMY_TAG);
        float closestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                currentTarget = enemy.transform;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Ignora o próprio jogador
        if (other.CompareTag("Player"))
            return;

        bool shouldDespawn = true;

        // Aplica dano se atingir um inimigo
        if (other.CompareTag(ENEMY_TAG))
        {
            if (hasAOE)
            {
                ApplyAOEDamage(other.transform.position);
            }
            else
            {
                ApplyDamage(other.gameObject);
            }

            // Se for piercing, não destrói imediatamente
            if (isPiercing)
            {
                currentPierceCount++;
                shouldDespawn = currentPierceCount >= maxPierceTargets;
            }
        }

        // Efeito de impacto (pooled quando possível)
        if (hitEffectPrefab != null)
        {
            VFXPoolManager.SpawnEffect(hitEffectPrefab, transform.position, Quaternion.identity, 2f);
        }

        if (hitSoundClip != null)
        {
            float pitch = 1f + Random.Range(-0.05f, 0.05f);
            AudioManager.Instance?.PlaySFX(hitSoundClip, transform.position, 1f, pitch);
        }

        if (shouldDespawn)
        {
            Despawn();
        }
    }

    private void ApplyDamage(GameObject target)
    {
        EnemyHealth enemyHealth = target.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage, damageType);
        }
    }

    private void ApplyAOEDamage(Vector3 center)
    {
        Collider[] hitColliders = Physics.OverlapSphere(center, aoeRadius);

        foreach (Collider col in hitColliders)
        {
            if (col.CompareTag(ENEMY_TAG))
            {
                ApplyDamage(col.gameObject);
            }
        }
    }

    private void Despawn()
    {
        if (lifetimeRoutine != null)
        {
            StopCoroutine(lifetimeRoutine);
            lifetimeRoutine = null;
        }

        if (VFXPoolManager.Instance != null)
        {
            VFXPoolManager.Instance.Despawn(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void OnSpawn()
    {
        currentPierceCount = 0;
        currentTarget = null;
    }

    public void OnDespawn()
    {
        if (lifetimeRoutine != null)
        {
            StopCoroutine(lifetimeRoutine);
            lifetimeRoutine = null;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}