using UnityEngine;

// TEMPORÁRIO - simula dano ao jogador para testar PlayerHealth e HealSpell
// antes de existir uma fonte real de dano (ataques de inimigos). Remover
// quando o combate contra o jogador estiver implementado.
public class PlayerHealthTester : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public float testDamageAmount = 20f;

    private void Update()
    {
        if (playerHealth == null) return;

        if (Input.GetKeyDown(KeyCode.H))
        {
            playerHealth.TakeDamage(testDamageAmount);
            Debug.Log($"[Teste] Dano aplicado: {testDamageAmount}. Vida atual: {playerHealth.CurrentHealth}/{playerHealth.MaxHealth}");
        }
    }
}