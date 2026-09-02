using UnityEngine;

// Feitiço de Fogo: clique rápido dispara um projétil (reaproveita
// ProjectileSpell.Cast() sem alteração). Segurar o botão ativa um ataque
// contínuo em cone de curto alcance, consumindo mana por segundo e
// aplicando cooldown próprio ao ser interrompido.
public class FireSpell : ProjectileSpell, IChanneledSpell
{
    [Header("Fogo - Canalização (segurar o botão)")]
    public float channelDamagePerSecond = 15f;
    public float channelManaPerSecond = 10f;
    public float channelRange = 6f;
    [Range(0f, 180f)] public float channelAngle = 30f;
    public float channelCooldown = 2f;
    [Tooltip("Camadas consideradas ao detectar inimigos dentro do cone de canalização.")]
    public LayerMask channelHitLayers;

    [Header("Fogo - Efeito Visual/Sonoro Contínuo")]
    [Tooltip("Prefab do efeito de lança-chamas (ex: partícula em cone). Instanciado ao começar a canalização, destruído ao soltar o botão.")]
    public GameObject channelVFXPrefab;
    [Tooltip("Som tocado em loop enquanto o botão estiver pressionado.")]
    public AudioClip channelLoopSound;

    private GameObject activeChannelVFX;
    private AudioSource activeChannelAudioSource;

    public bool CanBeginChannel()
    {
        return caster != null && currentCooldown <= 0f && caster.CurrentMana >= channelManaPerSecond * 0.1f;
    }

    public void BeginChannel()
    {
        SpawnChannelVFX();
        StartChannelLoopSound();
    }

    public void ChannelTick(float deltaTime)
    {
        float manaCostThisTick = channelManaPerSecond * deltaTime;

        if (caster.CurrentMana < manaCostThisTick)
        {
            EndChannel();
            return;
        }

        caster.ConsumeMana(manaCostThisTick);
        ApplyConeDamage(channelDamagePerSecond * deltaTime);
    }

    public void EndChannel()
    {
        currentCooldown = channelCooldown;
        StopChannelVFX();
        StopChannelLoopSound();
    }

    private void SpawnChannelVFX()
    {
        if (channelVFXPrefab == null || caster == null) return;

        Transform attachPoint = caster.spellCastPoint != null ? caster.spellCastPoint : playerCamera.transform;
        activeChannelVFX = Instantiate(channelVFXPrefab, attachPoint.position, attachPoint.rotation, attachPoint);
    }

    private void StopChannelVFX()
    {
        if (activeChannelVFX != null)
        {
            Destroy(activeChannelVFX);
            activeChannelVFX = null;
        }
    }

    private void StartChannelLoopSound()
    {
        if (channelLoopSound == null || playerCamera == null) return;

        activeChannelAudioSource = AudioManager.Instance?.PlaySFX(channelLoopSound, playerCamera.transform.position, 1f, 1f);
        if (activeChannelAudioSource != null)
        {
            activeChannelAudioSource.loop = true;
        }
    }

    private void StopChannelLoopSound()
    {
        if (activeChannelAudioSource != null)
        {
            activeChannelAudioSource.loop = false;
            activeChannelAudioSource.Stop();
            activeChannelAudioSource = null;
        }
    }

    private void ApplyConeDamage(float damageThisTick)
    {
        if (playerCamera == null) return;

        Collider[] hits = Physics.OverlapSphere(playerCamera.transform.position, channelRange, channelHitLayers);
        Vector3 forward = playerCamera.transform.forward;

        foreach (Collider col in hits)
        {
            if (!col.CompareTag("Enemy")) continue;

            Vector3 toTarget = (col.transform.position - playerCamera.transform.position).normalized;
            if (Vector3.Angle(forward, toTarget) <= channelAngle * 0.5f)
            {
                EnemyHealth enemyHealth = col.GetComponent<EnemyHealth>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(damageThisTick, damageType);
                }
            }
        }
    }
}