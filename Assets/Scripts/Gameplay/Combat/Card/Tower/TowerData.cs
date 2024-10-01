using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TowerData", menuName = "Custom/Cards/TowerData", order = 0)]
public class TowerData : BaseData
{
    public RuntimeAnimatorController AnimatorController;

    [Header("Defensive")]
    public int Life;
    public int Armor;

    [Header("Offensive")]
    public int AttackPower;
    public float AttackSpeed;
    public int Reach;
    public ProjectileType ProjectileType = ProjectileType.Normal;

    [Header("Utility")]
    public int Level = 1;
    public float MoveSpeed;
    public Race Race;

    [Header("Status")]
    public List<StatusConfig> StatusConfig = new List<StatusConfig>();

    [Header("Skills")]
    public List<SkillConfig> SkillConfigs = new List<SkillConfig>();
    public override CardType GetCardType()
    {
        return CardType;
    }

    public override int GetCost()
    {
        return Cost;
    }

    public override Color GetColor()
    {
        return Color;
    }

    public override T Clone<T>()
    {
        TowerData data = new TowerData();

        //base data
        data.id = id;
        data.Alliance = Alliance;
        data.CardType = CardType;
        data.Name = Name;
        data.Description = Description;
        data.Sprite = Sprite;
        data.Color = Color;

        data.Tags = new List<CardTag>(Tags);
        data.Cost = Cost;
        data.Faction = Faction;

        //tower data
        data.Level = Level;
        data.Life = Life;
        data.Armor = Armor;
        data.AttackPower = AttackPower;
        data.AttackSpeed = AttackSpeed;
        data.Reach = Reach;
        data.ProjectileType = ProjectileType;
        data.MoveSpeed = MoveSpeed;
        data.Race = Race;

        data.StatusConfig = new List<StatusConfig>(StatusConfig);
        data.SkillConfigs = new List<SkillConfig>(SkillConfigs);

        data.AnimatorController = AnimatorController;

        return (T)Convert.ChangeType(data, typeof(T));
    }

#if UNITY_EDITOR
    private string lastScriptableObjectName;

    protected virtual void OnValidate()
    {
        string prefix = string.Empty;

        if (CardType == CardType.Spell)
        {
            prefix = "Sp-";
        }
        else if (CardType == CardType.Unit)
        {
            if (Alliance == Alliance.Enemy)
                prefix = "Ene-";
            else if (Alliance == Alliance.Player)
            {
                prefix = "Tw-";
                if (Faction == Faction.COMMANDER)
                    prefix = "C-";
            }
        }

        if (string.IsNullOrEmpty(lastScriptableObjectName))
            lastScriptableObjectName = $"{prefix}{Race} {Name}";


        if (lastScriptableObjectName != $"{prefix}{Race} {Name}")
        {
            string thisFileNewName = $"{prefix}{Race} {Name}";
            string assetPath = UnityEditor.AssetDatabase.GetAssetPath(this.GetInstanceID());
            UnityEditor.AssetDatabase.RenameAsset(assetPath, thisFileNewName);
        }

    }
#endif

}

public enum Faction
{
    STR = 0,
    INT = 1,
    ENEMY = 2,
    COMMANDER = 3,
}

public enum Race
{
    Human = 0,
    Dwarf = 1,
    Elf = 2,
    Orc = 3,
    Goblin = 4,
}

public enum Alliance
{
    Player,
    Enemy,
}

public enum CardTag
{
    Normal = 0,
    Caster = 1,
    Adventurer = 2,
    NPC = 3,
}


