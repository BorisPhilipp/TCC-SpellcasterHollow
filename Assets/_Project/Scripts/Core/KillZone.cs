using UnityEngine;

[RequireComponent(typeof(Collider))]
public class KillZone : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";

    private void Reset()
    {
        // Garante que o collider vire trigger ao adicionar o componente
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other) => TryKill(other);

    // Cobre o caso do jogador nascer/respawnar já dentro da zona
    private void OnTriggerStay(Collider other) => TryKill(other);

    private void TryKill(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health == null) return;

        health.Kill();
    }
}