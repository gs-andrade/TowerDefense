using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class SkillUtil
{
    private static List<TowerInstance> instances = new List<TowerInstance>();
    public static void TryToUseSkill(TowerInstance tower, SkillOrStatusTrigger trigger)
    {
        var configs = tower.skillConfig;

        if (configs == null)
            return;

        for (int i = 0; i < configs.Count; i++)
        {
            var config = configs[i];
            if (config.SkillTrigger == trigger)
                ActiveSkill(config, tower);
        }
    }

    public static void ActiveSkill(SkillConfig skillConfig, TowerInstance tower)
    {
        instances.Clear();

        switch (skillConfig.SkillType)
        {
            case SkillType.Taunt:
                {
                    GetTargetsInAdjcentNodes(skillConfig, tower);
                    Taunt(ref tower);
                    break;
                }

            case SkillType.Strike:
                {
                    GetTargetsInAdjcentNodes(skillConfig, tower);
                    Strike(ref tower);
                    break;
                }

            case SkillType.GainGold:
                {

                    break;
                }

            case SkillType.GainMana:
                {
                    UIManaControl.Instance.IncreaseMana(1);
                    break;
                }
        }
    }

    private static void GetTargetsInAdjcentNodes(SkillConfig skillConfig, TowerInstance tower)
    {
        if (skillConfig.AllianceEffect == SpellAllianceEffect.Enemy)
            TargetAquisitionUtil.GetEnemiesInAdjacentNodes(Grid.Instance.TryGetNode(tower.GetPosition()), ref instances);
        else if (skillConfig.AllianceEffect == SpellAllianceEffect.Player)
            TargetAquisitionUtil.GetPlayerTowerInAdjacentNodes(Grid.Instance.TryGetNode(tower.GetPosition()), ref instances);
    }

    private static void Strike(ref TowerInstance tower)
    {
        var damageSettings = tower.GetDamageSettings();

        for (int i = 0; i < instances.Count; i++)
            instances[i].TakeDamage(damageSettings);
    }
    private static void Taunt(ref TowerInstance tower)
    {
        for (int i = 0; i < instances.Count; i++)
            instances[i].parentInstance.ForceTarget(tower);
    }
}

