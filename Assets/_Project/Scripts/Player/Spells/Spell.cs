using UnityEngine;

/// <summary>
/// Classe base abstrata para todos os feitiços do jogo.
/// Define propriedades comuns e comportamento básico que todos os feitiços devem ter.
/// </summary>
public abstract class Spell : MonoBehaviour
{
    [Header("Informações Básicas do Feitiço")]
    public string spellName = "Feitiço Básico";
    public Sprite spellIcon;
    
    [Header("Propriedades de Dano")]
    public float baseDamage = 10f;
    public DamageType damageType;
    
    [Header("Propriedades de Cooldown")]
    public float cooldownTime = 1.0f;
    [HideInInspector] public float currentCooldown = 0f;
    
    [Header("Propriedades de Mana")]
    public float manaCost = 10f;
    
    [Header("Efeitos Visuais e Sonoros")]
    public GameObject castEffect;
    public AudioClip castSound;
    public GameObject hitEffect;
    public AudioClip hitSound;
    
    protected PlayerSpellCaster caster;
    protected Camera playerCamera;
    
    public enum DamageType
    {
        Fire,       // Dano de fogo
        Ice,        // Dano de gelo
        Lightning,  // Dano elétrico
        Arcane,     // Dano arcano
        Dark,       // Dano sombrio
        Holy        // Dano sagrado
    }
    
    /// <summary>
    /// Inicializa o feitiço com referências necessárias
    /// </summary>
    public virtual void Initialize(PlayerSpellCaster spellCaster, Camera cam)
    {
        caster = spellCaster;
        playerCamera = cam;
    }
    
    /// <summary>
    /// Verifica se o feitiço pode ser conjurado
    /// </summary>
    public virtual bool CanCast()
    {
        return currentCooldown <= 0f && caster.CurrentMana >= manaCost;
    }
    
    /// <summary>
    /// Método abstrato que deve ser implementado por cada feitiço específico
    /// </summary>
    public abstract void Cast();
    
    /// <summary>
    /// Inicia o cooldown do feitiço
    /// </summary>
    protected virtual void StartCooldown()
    {
        currentCooldown = cooldownTime;
        caster.ConsumeMana(manaCost);
    }
    
    /// <summary>
    /// Atualiza o cooldown do feitiço
    /// </summary>
    public virtual void UpdateCooldown()
    {
        if (currentCooldown > 0f)
        {
            currentCooldown -= Time.deltaTime;
        }
    }
    
    /// <summary>
    /// Retorna o progresso do cooldown (0 = pronto, 1 = acabou de usar)
    /// </summary>
    public float GetCooldownProgress()
    {
        if (cooldownTime <= 0f) return 0f;
        return Mathf.Clamp01(currentCooldown / cooldownTime);
    }
    
    /// <summary>
    /// Reproduz efeito visual no ponto de conjuração
    /// </summary>
    protected void PlayCastEffect()
    {
        if (castEffect != null)
        {
            Instantiate(castEffect, playerCamera.transform.position, playerCamera.transform.rotation);
        }
        
        if (castSound != null && caster != null)
        {
            AudioSource.PlayClipAtPoint(castSound, playerCamera.transform.position);
        }
    }
    
    /// <summary>
    /// Reproduz efeito visual no ponto de impacto
    /// </summary>
    protected void PlayHitEffect(Vector3 position, Quaternion rotation)
    {
        if (hitEffect != null)
        {
            Instantiate(hitEffect, position, rotation);
        }
        
        if (hitSound != null)
        {
            AudioSource.PlayClipAtPoint(hitSound, position);
        }
    }
}