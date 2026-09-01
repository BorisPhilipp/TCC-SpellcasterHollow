using UnityEngine;
using System;

// Gerencia a vida do jogador: dano, cura e morte.
// Segue o mesmo padrão do PlayerSpellCaster: referência direta a uma view
// de UI atribuída no Inspector, sem eventos globais/estáticos.
public class PlayerHealth : MonoBehaviour
{
    [Header("Vida")]
    public float maxHealth = 100f;
    public float currentHealth = 100f;

    [Header("UI")]
    public HealthBarView healthBarView;

    [Header("Áudio")]
    public AudioClip hurtSound;
    public AudioClip deathSound;

    public bool IsDead { get; private set; }
    
    // Disparado quando a vida chega a zero. Quem escutar decide o que
    // fazer (tela de morte, recarregar fase, etc.) - PlayerHealth não
    // sabe disso, apenas avisa.
    public event Action OnDeath;

    private void Start()
    {
        currentHealth = maxHealth;
        IsDead = false;

        if (healthBarView != null)
        {
            healthBarView.UpdateHealthBar(currentHealth, maxHealth);
        }
    }

    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f) return;

        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0f);

        if (healthBarView != null)
        {
            healthBarView.UpdateHealthBar(currentHealth, maxHealth);
        }

        if (hurtSound != null)
        {
            AudioManager.Instance?.PlaySFX2D(hurtSound);
        }

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;

        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);

        if (healthBarView != null)
        {
            healthBarView.UpdateHealthBar(currentHealth, maxHealth);
        }
    }

    private void Die()
    {
        IsDead = true;

        if (deathSound != null)
        {
            AudioManager.Instance?.PlaySFX2D(deathSound);
        }

        Debug.Log("[PlayerHealth] Jogador morreu.");
        OnDeath?.Invoke();
    }

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
}