using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ILevelUpBonus  
{
    int GetMinimunLevel();

    Rarity GetRarity();

    void ModifyCard<T>(ref T card); 
}

