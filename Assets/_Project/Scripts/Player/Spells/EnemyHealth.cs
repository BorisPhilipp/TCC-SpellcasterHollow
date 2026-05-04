using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Sistema de saúde para inimigos com suporte a diferentes tipos de dano e resistências
/// </summary>
public class EnemyHealth : MonoBehaviour
{
    [Header("Saúde")]
    public float maxHealth = 100f;
    private float currentHealth;
    
    [Header("Resistências Elementais (0 = normal, 0.5 = 50% resistência, -0.5 = 50% fraqueza)")]
    [Range(-1f, 1f)] public float fireResistance = 0f;
    [Range(-1f, 1f)] public float iceResistance = 0f;
    [Range(-1f, 1f)] public float lightningResistance = 0f;
    [Range(-1f, 1f)] public float arcaneResistance = 0f;
    [Range(-1f, 1f)] public float darkResistance = 0f;
    [Range(-1f, 1f)] public float holyResistance = 0f;
    
    [Header("Efeitos Visuais")]
    public GameObject deathEffect;
    public GameObject damageEffect;
    
    [Header("Feedback de Dano")]
    public bool showDamageNumbers = true;
    public GameObject damageNumberPrefab;
    
    [Header("Eventos")]
    public UnityEvent onDeath;
    public UnityEvent<float> onTakeDamage; // passa o dano recebido
    
    private bool isDead = false;
    
    private void Start()
    {
        currentHealth = maxHealth;
    }
    
    /// <summary>
    /// Aplica dano ao inimigo, considerando resistências
    /// </summary>
    public void TakeDamage(float damage, Spell.DamageType damageType)
    {
        if (isDead) return;
        
        // Calcula dano final baseado em resistências
        float finalDamage = CalculateDamage(damage, damageType);
        
        currentHealth -= finalDamage;
        
        // Feedback visual
        ShowDamageEffect(finalDamage, damageType);
        
        // Evento de dano
        onTakeDamage?.Invoke(finalDamage);
        
        // Verifica morte
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    /// <summary>
    /// Calcula o dano final baseado no tipo e resistências
    /// </summary>
    private float CalculateDamage(float baseDamage, Spell.DamageType damageType)
    {
        float resistance = 0f;
        
        switch (damageType)
        {
            case Spell.DamageType.Fire:
                resistance = fireResistance;
                break;
            case Spell.DamageType.Ice:
                resistance = iceResistance;
                break;
            case Spell.DamageType.Lightning:
                resistance = lightningResistance;
                break;
            case Spell.DamageType.Arcane:
                resistance = arcaneResistance;
                break;
            case Spell.DamageType.Dark:
                resistance = darkResistance;
                break;
            case Spell.DamageType.Holy:
                resistance = holyResistance;
                break;
        }
        
        // Fórmula de resistência:
        // Resistência positiva reduz dano (0.5 = metade do dano)
        // Resistência negativa aumenta dano (-0.5 = 150% do dano)
        float damageMultiplier = 1f - resistance;
        
        return baseDamage * damageMultiplier;
    }
    
    /// <summary>
    /// Mostra efeito visual de dano
    /// </summary>
    private void ShowDamageEffect(float damage, Spell.DamageType damageType)
    {
        // Efeito de partículas
        if (damageEffect != null)
        {
            GameObject effect = Instantiate(damageEffect, transform.position, Quaternion.identity);
            Destroy(effect, 1f);
        }
        
        // Número de dano flutuante
        if (showDamageNumbers && damageNumberPrefab != null)
        {
            GameObject damageNumber = Instantiate(damageNumberPrefab, transform.position + Vector3.up * 2f, Quaternion.identity);
            DamageNumber dmgNum = damageNumber.GetComponent<DamageNumber>();
            if (dmgNum != null)
            {
                dmgNum.SetDamage(damage, GetDamageColor(damageType));
            }
        }
    }
    
    /// <summary>
    /// Retorna cor baseada no tipo de dano
    /// </summary>
    private Color GetDamageColor(Spell.DamageType damageType)
    {
        switch (damageType)
        {
            case Spell.DamageType.Fire:
                return new Color(1f, 0.3f, 0f); // Laranja
            case Spell.DamageType.Ice:
                return new Color(0.3f, 0.7f, 1f); // Azul claro
            case Spell.DamageType.Lightning:
                return new Color(1f, 1f, 0.3f); // Amarelo
            case Spell.DamageType.Arcane:
                return new Color(0.8f, 0.3f, 1f); // Roxo
            case Spell.DamageType.Dark:
                return new Color(0.3f, 0f, 0.5f); // Roxo escuro
            case Spell.DamageType.Holy:
                return new Color(1f, 1f, 0.8f); // Dourado
            default:
                return Color.white;
        }
    }
    
    /// <summary>
    /// Mata o inimigo
    /// </summary>
    private void Die()
    {
        if (isDead) return;
        
        isDead = true;
        
        // Efeito de morte
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }
        
        // Evento de morte
        onDeath?.Invoke();
        
        // Destroi o inimigo
        Destroy(gameObject, 0.1f);
    }
    
    /// <summary>
    /// Cura o inimigo (para mecânicas especiais)
    /// </summary>
    public void Heal(float amount)
    {
        if (isDead) return;
        
        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
    }
    
    /// <summary>
    /// Retorna a porcentagem de vida atual (0-1)
    /// </summary>
    public float GetHealthPercentage()
    {
        return currentHealth / maxHealth;
    }
    
    /// <summary>
    /// Verifica se o inimigo está vivo
    /// </summary>
    public bool IsAlive()
    {
        return !isDead;
    }
}