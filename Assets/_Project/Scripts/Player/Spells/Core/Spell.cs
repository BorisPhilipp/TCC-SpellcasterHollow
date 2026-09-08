using UnityEngine;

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
    [Tooltip("Prefab tocado no ponto de conjuração. Pode ser um SpellImpactVFX combinando várias partículas (faíscas, fumaça, etc.)")]
    public GameObject castEffect;
    public AudioClip castSound;
    [Tooltip("Prefab tocado no ponto de impacto. Pode ser um SpellImpactVFX combinando várias partículas (faíscas, fumaça, etc.)")]
    public GameObject hitEffect;
    public AudioClip hitSound;
    [Tooltip("Tempo de vida usado como fallback apenas quando o efeito NÃO tem um SpellImpactVFX/IPoolable próprio")]
    public float effectFallbackLifetime = 2f;
    [Tooltip("Variação aleatória de pitch aplicada aos sons deste feitiço, para evitar repetição robótica a cada cast")]
    [Range(0f, 0.3f)] public float pitchVariation = 0.05f;

    protected PlayerSpellCaster caster;
    protected Camera playerCamera;

    public enum DamageType
    {
        Fire,       // Dano de fogo
        Ice,        // Dano de gelo
        Lightning,  // Dano elétrico
        Wind,       // Força de vento
        Dark,       // Dano sombrio ou Trevas
    }

    // Inicializa o feitiço com referências necessárias
    public virtual void Initialize(PlayerSpellCaster spellCaster, Camera cam)
    {
        caster = spellCaster;
        playerCamera = cam;
    }

    // Verifica se o feitiço pode ser conjurado
    public virtual bool CanCast()
    {
        if (caster == null || playerCamera == null) return false;
        return currentCooldown <= 0f && caster.CurrentMana >= manaCost;
    }
    public abstract void Cast();

    // Inicia o cooldown do feitiço
    protected virtual void StartCooldown()
    {
        currentCooldown = cooldownTime;
        caster.ConsumeMana(manaCost);
    }

    // Atualiza o cooldown do feitiço
    public virtual void UpdateCooldown()
    {
        if (currentCooldown > 0f)
        {
            currentCooldown -= Time.deltaTime;
            if (currentCooldown < 0f) currentCooldown = 0f;
        }
    }

    // Retorna o progresso do cooldow
    public float GetCooldownProgress()
    {
        if (cooldownTime <= 0f) return 0f;
        return Mathf.Clamp01(currentCooldown / cooldownTime);
    }

    // Reproduz efeito visual no ponto de conjuração 
    protected void PlayCastEffect()
    {
        if (castEffect != null && playerCamera != null)
        {
            VFXPoolManager.SpawnEffect(castEffect, playerCamera.transform.position, playerCamera.transform.rotation, effectFallbackLifetime);
        }

        if (castSound != null && caster != null)
        {
            float pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            AudioManager.Instance?.PlaySFX(castSound, playerCamera.transform.position, 1f, pitch);
        }
    }

    // Reproduz efeito visual no ponto de impacto
    protected void PlayHitEffect(Vector3 position, Quaternion rotation)
    {
        if (hitEffect != null)
        {
            VFXPoolManager.SpawnEffect(hitEffect, position, rotation, effectFallbackLifetime);
        }

        if (hitSound != null)
        {
            float pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            AudioManager.Instance?.PlaySFX(hitSound, position, 1f, pitch);
        }
    }
}