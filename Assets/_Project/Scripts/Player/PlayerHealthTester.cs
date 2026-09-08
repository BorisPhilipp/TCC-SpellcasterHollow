using UnityEngine;

// simula dano ao jogador para testar PlayerHealth e HealSpell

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