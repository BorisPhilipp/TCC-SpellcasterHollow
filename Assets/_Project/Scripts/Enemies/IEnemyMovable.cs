using UnityEngine;

// Interface comum entre EnemyMovement (terrestre, NavMesh) e o futuro
// EnemyAerialMovement (Floating Eye). Permite que o EnemySpriteAnimator
// leia a velocidade do inimigo sem saber qual implementação de movimento
// está sendo usada.
public interface IEnemyMovable
{
    Vector3 Velocity { get; }
}