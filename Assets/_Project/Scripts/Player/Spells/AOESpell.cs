using UnityEngine;
using System.Collections;

/// <summary>
/// Feitiço que cria uma área de efeito no local alvo
/// Exemplo: Explosão de Fogo, Nevasca, Círculo Sagrado
/// </summary>
public class AOESpell : Spell
{
    [Header("Configurações de AOE")]
    public float radius = 5f;
    public float maxCastRange = 30f;
    public LayerMask groundLayer;
    
    [Header("Tipo de AOE")]
    public AOEType aoeType;
    public float duration = 3f; // apenas para DoT
    public float tickRate = 0.5f; // dano a cada X segundos (DoT)
    
    [Header("Efeitos Visuais")]
    public GameObject aoePrefab; // prefab do efeito visual da área
    public bool showCastIndicator = true;
    public Material indicatorMaterial;
    
    public enum AOEType
    {
        Instant,        // Dano instantâneo na área
        DamageOverTime, // Dano ao longo do tempo (DoT)
        Persistent      // Área que persiste e causa dano continuamente
    }
    
    public override void Cast()
    {
        if (!CanCast()) return;
        
        // Raycast para encontrar onde conjurar
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;
        
        Vector3 targetPosition;
        
        if (Physics.Raycast(ray, out hit, maxCastRange, groundLayer))
        {
            targetPosition = hit.point;
        }
        else
        {
            targetPosition = playerCamera.transform.position + playerCamera.transform.forward * maxCastRange;
        }
        
        StartCooldown();
        PlayCastEffect();
        
        // Cria a área de efeito
        switch (aoeType)
        {
            case AOEType.Instant:
                CastInstantAOE(targetPosition);
                break;
            case AOEType.DamageOverTime:
                CastDoTAOE(targetPosition);
                break;
            case AOEType.Persistent:
                CastPersistentAOE(targetPosition);
                break;
        }
    }
    
    /// <summary>
    /// AOE de dano instantâneo
    /// </summary>
    private void CastInstantAOE(Vector3 position)
    {
        // Efeito visual
        if (aoePrefab != null)
        {
            GameObject effect = Instantiate(aoePrefab, position, Quaternion.identity);
            Destroy(effect, 2f);
        }
        
        PlayHitEffect(position, Quaternion.identity);
        
        // Aplica dano a todos na área
        ApplyDamageInRadius(position, baseDamage);
    }
    
    /// <summary>
    /// AOE com dano ao longo do tempo
    /// </summary>
    private void CastDoTAOE(Vector3 position)
    {
        GameObject aoeObject = new GameObject("DoT_AOE");
        aoeObject.transform.position = position;
        
        DoTArea dotArea = aoeObject.AddComponent<DoTArea>();
        dotArea.Initialize(position, radius, baseDamage, damageType, duration, tickRate, aoePrefab, hitEffect);
    }
    
    /// <summary>
    /// AOE persistente
    /// </summary>
    private void CastPersistentAOE(Vector3 position)
    {
        GameObject aoeObject = new GameObject("Persistent_AOE");
        aoeObject.transform.position = position;
        
        PersistentArea persistentArea = aoeObject.AddComponent<PersistentArea>();
        persistentArea.Initialize(position, radius, baseDamage, damageType, duration, aoePrefab);
    }
    
    /// <summary>
    /// Aplica dano a todos os inimigos em um raio
    /// </summary>
    private void ApplyDamageInRadius(Vector3 center, float damage)
    {
        Collider[] hitColliders = Physics.OverlapSphere(center, radius);
        
        foreach (Collider col in hitColliders)
        {
            if (col.CompareTag("Enemy"))
            {
                EnemyHealth enemyHealth = col.GetComponent<EnemyHealth>();
                if (enemyHealth != null)
                {
                    // Opcional: aplicar falloff de dano baseado na distância
                    float distance = Vector3.Distance(center, col.transform.position);
                    float damageMultiplier = 1f - (distance / radius) * 0.5f; // dano reduz até 50% na borda
                    
                    enemyHealth.TakeDamage(damage * damageMultiplier, damageType);
                }
            }
        }
    }
    
    /// <summary>
    /// Visualiza o raio da área no editor
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}

/// <summary>
/// Componente para áreas de dano ao longo do tempo
/// </summary>
public class DoTArea : MonoBehaviour
{
    private Vector3 center;
    private float radius;
    private float damage;
    private Spell.DamageType damageType;
    private float duration;
    private float tickRate;
    private GameObject visualEffect;
    
    public void Initialize(Vector3 pos, float rad, float dmg, Spell.DamageType type, 
                          float dur, float tick, GameObject effect, GameObject hitFX)
    {
        center = pos;
        radius = rad;
        damage = dmg;
        damageType = type;
        duration = dur;
        tickRate = tick;
        
        if (effect != null)
        {
            visualEffect = Instantiate(effect, pos, Quaternion.identity, transform);
        }
        
        StartCoroutine(DamageOverTime());
    }
    
    private IEnumerator DamageOverTime()
    {
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            ApplyTickDamage();
            yield return new WaitForSeconds(tickRate);
            elapsed += tickRate;
        }
        
        Destroy(gameObject);
    }
    
    private void ApplyTickDamage()
    {
        Collider[] hitColliders = Physics.OverlapSphere(center, radius);
        
        foreach (Collider col in hitColliders)
        {
            if (col.CompareTag("Enemy"))
            {
                EnemyHealth enemyHealth = col.GetComponent<EnemyHealth>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(damage, damageType);
                }
            }
        }
    }
}

/// <summary>
/// Componente para áreas persistentes que causam dano ao entrar
/// </summary>
public class PersistentArea : MonoBehaviour
{
    private float radius;
    private float damage;
    private Spell.DamageType damageType;
    private GameObject visualEffect;
    private SphereCollider triggerCollider;
    
    public void Initialize(Vector3 pos, float rad, float dmg, Spell.DamageType type, 
                          float dur, GameObject effect)
    {
        transform.position = pos;
        radius = rad;
        damage = dmg;
        damageType = type;
        
        // Configura collider trigger
        triggerCollider = gameObject.AddComponent<SphereCollider>();
        triggerCollider.radius = radius;
        triggerCollider.isTrigger = true;
        
        if (effect != null)
        {
            visualEffect = Instantiate(effect, pos, Quaternion.identity, transform);
        }
        
        Destroy(gameObject, dur);
    }
    
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                // Aplica dano a cada frame (pode ser ajustado com cooldown por inimigo)
                enemyHealth.TakeDamage(damage * Time.deltaTime, damageType);
            }
        }
    }
}