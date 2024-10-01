using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyInstance : IInstace
{
    public float DelayToStartMoving;
    public Node FinalNode;
    public Node CurrentNode;
    public TowerInstance Tower;
    public IDamagable Target;
    public IDamagable ForcedTarget;
    public float NodeSize;
    public TowerInstance King;

    public void ForceTarget(IDamagable target)
    {
        if (target != null)
            ForcedTarget = target;
    }

    public Node GetCurrentNode()
    {
        return CurrentNode;
    }

    public void OnTakeDamage(IDamagable damager)
    {
        if (Target == null && damager != null)
            Target = damager;
    }

    public void UpdateEnemyTower()
    {
        if (Tower.attackCooldown > 0)
            Tower.attackCooldown -= Time.deltaTime;

        if (ForcedTarget != null)
        {
            if (ForcedTarget.IsAlive())
                Target = ForcedTarget;
            else
                ForcedTarget = null;
        }

        if (Target != null && Target.IsAlive())
        {
            var targetPosition = Target.GetPosition();

            if (Vector2.Distance(Tower.cachedTransform.position, targetPosition) > Tower.Reach * NodeSize)
            {
                Move(targetPosition);
            }
            else if (Tower.attackCooldown <= 0)
            {
                Attack();
            }
        }
        else if (DelayToStartMoving <= 0)
        {
            Move(FinalNode.WorldPosition);

            if (Tower.GetPosition() == FinalNode.WorldPosition)
            {
                Target = King;
            }
        }
        else
            DelayToStartMoving -= Time.deltaTime;
    }

    private void Move(Vector2 targetPosition)
    {
        if (Tower.CanMove())
        {
            Tower.cachedTransform.position = Vector2.MoveTowards(Tower.cachedTransform.position, targetPosition, Tower.GetMoveSpeedWithBuff() * Time.deltaTime);
        }
    }

    private void Attack()
    {
        if (Tower.CanAttack())
        {
            Tower.attackCooldown = 1 / Tower.AttackSpeed;
            Tower.AttackTarget(Target);
        }
    }
}
