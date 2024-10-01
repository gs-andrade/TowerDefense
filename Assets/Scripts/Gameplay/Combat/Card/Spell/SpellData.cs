using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public abstract class SpellData : BaseData, ISpell
{
    public SpellTargetSelection SpellTargetSelection;
    public SpellAllianceEffect SpellAllianceEffect;

    public abstract void CastSpell(Node node);

    public override CardType GetCardType()
    {
        return CardType;
    }

    public override Color GetColor()
    {
        return Color;
    }

    public override int GetCost()
    {
        return Cost;
    }

    public override T Clone<T>()
    {
        throw new System.NotImplementedException();
    }

#if UNITY_EDITOR

   /* protected override void OnValidate()
    {
        CardType = CardType.Spell;

        base.OnValidate();
    }*/

#endif
}



public enum SpellTargetSelection
{
    SingleSquare,
    Cross,
}

public enum SpellAllianceEffect
{
    Enemy,
    Player,
    Both,
}

