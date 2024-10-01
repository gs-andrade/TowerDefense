using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class LevelUpTowerBase : ScriptableObject
{
    public string Description;
    public int MinimunLevel = 0;
    public int MaximunLevel = 9;
    public Rarity Rarity;
    public int GetMinimunLevel()
    {
        return MinimunLevel;
    }


    public abstract void LevelUpTower(ref TowerData data);
}
public enum Rarity
{
    Bronze,
    Silver,
    Gold,
    Platinum
}

