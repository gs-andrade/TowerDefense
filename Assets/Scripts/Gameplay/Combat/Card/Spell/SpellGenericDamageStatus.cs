using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SpellGenericDamageStatus", menuName = "Custom/Cards/Spell/SpellGenericDamageStatus")]
public class SpellGenericDamageStatus : SpellData
{
    public DamageSettings DamageSettings;
    private List<TowerInstance> instances = new List<TowerInstance>();
    public override void CastSpell(Node node)
    {
        instances.Clear();
        SpellUtil.GetSpellTargets(SpellTargetSelection, SpellAllianceEffect, node, ref instances);

        if(instances.Count > 0)
        {
            for(int i = 0; i < instances.Count; i++)
            {
                var instance = instances[i];
                if (instance.IsAlive())
                {
                    if (DamageSettings.Damage > 0)
                        instance.TakeDamage(DamageSettings);
                    else
                        StatusUtil.ApplyStatusToTower(ref instance, ref DamageSettings);
                }
            }
        }
    }
}
