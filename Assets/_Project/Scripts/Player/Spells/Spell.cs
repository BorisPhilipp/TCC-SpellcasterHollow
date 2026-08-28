using UnityEngine;

/// Classe base abstrata para todos os feitiços do jogo.
/// Define propriedades comuns e comportamento básico que todos os feitiços devem ter.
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
    
    /// Inicializa o feitiço com referências necessárias
    public virtual void Initialize(PlayerSpellCaster spellCaster, Camera cam)
    {
        caster = spellCaster;
        playerCamera = cam;
    }
    
    /// Verifica se o feitiço pode ser conjurado
    public virtual bool CanCast()
    {
        return currentCooldown <= 0f && caster.CurrentMana >= manaCost;
    }
    
    /// Método abstrato que deve ser implementado por cada feitiço específico
    public abstract void Cast();
    
    /// Inicia o cooldown do feitiço
    protected virtual void StartCooldown()
    {
        currentCooldown = cooldownTime;
        caster.ConsumeMana(manaCost);
    }
    
    /// Atualiza o cooldown do feitiço
    public virtual void UpdateCooldown()
    {
        if (currentCooldown > 0f)
        {
            currentCooldown -= Time.deltaTime;
        }
    }
    
    /// Retorna o progresso do cooldown (0 = pronto, 1 = acabou de usar)
    public float GetCooldownProgress()
    {
        if (cooldownTime <= 0f) return 0f;
        return Mathf.Clamp01(currentCooldown / cooldownTime);
    }
    
    /// Reproduz efeito visual no ponto de conjuração
    protected void PlayCastEffect()
    {
        if (castEffect != null)
        {
            Instantiate(castEffect, playerCamera.transform.position, playerCamera.transform.rotation);
        }
        
        if (castSound != null && caster != null)
        {
            AudioManager.Instance?.PlaySFX(castSound, playerCamera.transform.position);
        }
    }
    
    /// Reproduz efeito visual no ponto de impacto
    protected void PlayHitEffect(Vector3 position, Quaternion rotation)
    {
        if (hitEffect != null)
        {
            Instantiate(hitEffect, position, rotation);
        }
        
        if (hitSound != null)
        {
            AudioManager.Instance?.PlaySFX(hitSound, position);
        }
    }
}