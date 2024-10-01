using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SpellUtil 
{
   public static void GetSpellTargets(SpellTargetSelection targetSelection,
       SpellAllianceEffect allianceEffect, Node node ,ref List<TowerInstance> instances)
    {
        switch (targetSelection) 
        {
            case SpellTargetSelection.Cross:
                {
                    if (allianceEffect == SpellAllianceEffect.Enemy || allianceEffect == SpellAllianceEffect.Both)
                    {
                        TargetAquisitionUtil.GetEnemiesInAdjacentNodes(node, ref instances, true);
                    }
                    if (allianceEffect == SpellAllianceEffect.Player || allianceEffect == SpellAllianceEffect.Both)
                    {
                        TargetAquisitionUtil.GetPlayerTowerInAdjacentNodes(node, ref instances, true);
                    }
                    break;
                }

            case SpellTargetSelection.SingleSquare:
                {
                    if (allianceEffect == SpellAllianceEffect.Enemy || allianceEffect == SpellAllianceEffect.Both)
                    {
                        TargetAquisitionUtil.GetEnemysInNode(ref node, ref instances);
                    }
                    if (allianceEffect == SpellAllianceEffect.Player || allianceEffect == SpellAllianceEffect.Both)
                    {
                        if (node.playerTowerInstance != null)
                            instances.Add(node.playerTowerInstance);
                    }
                }
                break;

        }

       
    }
}
