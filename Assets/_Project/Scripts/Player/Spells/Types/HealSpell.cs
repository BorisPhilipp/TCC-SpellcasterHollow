using UnityEngine;

// Feitiço de Cura: restaura vida do jogador. Reaproveita os campos
// herdados de Spell (manaCost, cooldownTime, CanCast) sem precisar de
// campos novos além de healAmount.
public class HealSpell : Spell
{
    [Header("Cura")]
    public float healAmount = 30f;

    [Tooltip("Preenchido automaticamente a partir do caster, se não atribuído manualmente.")]
    public PlayerHealth playerHealth;

    public override void Initialize(PlayerSpellCaster spellCaster, Camera cam)
    {
        base.Initialize(spellCaster, cam);

        if (playerHealth == null && spellCaster != null)
        {
            playerHealth = spellCaster.GetComponent<PlayerHealth>();
        }
    }

    public override void Cast()
    {
        if (!CanCast()) return;

        if (playerHealth == null)
        {
            Debug.LogWarning($"[HealSpell] '{spellName}' não encontrou um PlayerHealth para curar.");
            return;
        }

        StartCooldown();
        PlayCastEffect();

        playerHealth.Heal(healAmount);
    }
}