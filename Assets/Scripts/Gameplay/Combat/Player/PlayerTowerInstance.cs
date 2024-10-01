using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTowerInstance : IInstace
{
    public Node StartNode;
    public TowerInstance Tower;
    public IDamagable Target;

    public Node GetCurrentNode()
    {
        return StartNode;
    }

    public bool isEmpty()
    {
        return Tower == null;
    }

    public void OnTakeDamage(IDamagable damager)
    {
        if (!Tower.IsAlive())
            StartNode.RemoveTowerInstance();

    }

    public void RemoveSelFromNode()
    {
        StartNode.RemoveTowerInstance();
    }

    public void UpdatePlayerTower()
    {
        if (Tower.attackCooldown > 0)
            Tower.attackCooldown -= Time.deltaTime;

        StatusUtil.UpdateTowerStatus(ref Tower);

        if(Target != null)
        {
            if (Target.IsAlive())
            {
                if (Tower.CanAttack() && Tower.attackCooldown <= 0)
                {
                    Tower.AttackTarget(Target);
                }
            }
            else
            {
                Target = null;
            }

        }
       
    }

    public void ForceTarget(IDamagable target)
    {
        if (target != null)
            Target = target;
    }
}
