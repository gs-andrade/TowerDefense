using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class Status 
{
    public StatusType StatusType;
    [HideInInspector()]
    public float Duration;
    [HideInInspector()]
    public float DelayForNextTick;
}
[Serializable]
public class StatusConfig
{
    public SkillOrStatusTrigger StatusApplierTrigger;
    public StatusType StatusType;
    public SpellAllianceEffect AllianceEffect;
}

public enum SkillOrStatusTrigger
{
    OnPlay,
    OnAttack,
    ThirdAttack,
    FifthAttack,
    TenthAttack,
    OnDeath,
    OnKill,

}

public enum EffectArea
{
    Self,
    Adjacents,
    SelfAndAdjacents,
}

public enum StatusType
{
    Poison = 0,
    Stun = 2,
    Root = 3,
    Strong = 4,
    Weak = 5,
    Haste = 6,
    Slow = 7
}
