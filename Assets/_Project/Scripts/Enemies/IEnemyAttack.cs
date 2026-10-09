// Contrato comum entre ataques corpo a corpo (EnemyAttack) e à distância
// (RangedEnemyAttack), permitindo que EnemyAIController funcione com
// qualquer um dos dois sem duplicar a máquina de estados.
public interface IEnemyAttack
{
    float AttackRange { get; }
    bool CanAttack();
    void Attack(PlayerHealth target);
}