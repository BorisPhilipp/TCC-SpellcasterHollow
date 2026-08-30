/// <summary>
/// Implementado por qualquer componente que precise ser notificado quando seu
/// GameObject é retirado da pool (OnSpawn) ou devolvido a ela (OnDespawn).
/// Use isso em efeitos de partículas, projéteis, números de dano, etc.
/// </summary>
public interface IPoolable
{
    /// <summary>Chamado assim que o objeto é ativado e posicionado pelo VFXPoolManager.</summary>
    void OnSpawn();

    /// <summary>Chamado assim que o objeto é devolvido à pool (antes de ser desativado).</summary>
    void OnDespawn();
}