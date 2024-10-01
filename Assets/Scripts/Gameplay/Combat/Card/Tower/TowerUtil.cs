using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class TowerUtil 
{
    public static float GetTowerAttribute(ref TowerData data, TowerAttributeIndex index)
    {
        float attribute = 0;

        switch (index)
        {
            case TowerAttributeIndex.Life:
                {
                    attribute = data.Life;
                    break;
                }

            case TowerAttributeIndex.Attack:
                {
                    attribute = data.AttackPower;
                    break;
                }

            case TowerAttributeIndex.Speed:
                {
                    attribute = data.AttackSpeed;
                    break;
                }

            case TowerAttributeIndex.Range:
                {
                    attribute = data.Reach;
                    break;
                }

            case TowerAttributeIndex.Armor:
                {
                    attribute = data.Armor;
                    break;
                }
        }

        return attribute;
    }

    private static void SetTowerAttribute(ref TowerData data, TowerAttributeIndex index, float newValue)
    {
        switch (index)
        {
            case TowerAttributeIndex.Life:
                {
                    data.Life = Mathf.CeilToInt(newValue);
                    break;
                }

            case TowerAttributeIndex.Attack:
                {
                    data.AttackPower = Mathf.CeilToInt(newValue);
                    break;
                }

            case TowerAttributeIndex.Speed:
                {
                    data.AttackSpeed = newValue;
                    break;
                }

            case TowerAttributeIndex.Range:
                {
                    data.Reach = Mathf.CeilToInt(newValue);
                    break;
                }

            case TowerAttributeIndex.Armor:
                {
                    data.Armor = Mathf.CeilToInt(newValue);
                    break;
                }

            case TowerAttributeIndex.Movement:
                {
                    data.MoveSpeed = newValue;
                    break;
                }
        }

    }

    public static void CopyList<T>(ref List<T> listToGetContents, List<T> ListToPassContents)
    {
        if (listToGetContents == null)
            listToGetContents = new List<T>();

        listToGetContents.Clear();

        for(int i = 0; i < ListToPassContents.Count; i++)
        {
            listToGetContents.Add(ListToPassContents[i]);
        }
    }

    public static void LevelUpTowerAttribute(ref TowerData data, ref LevelUpAttributtesInfo[] LevelUpAttributtesInfo)
    {
        for (int i = 0; i < LevelUpAttributtesInfo.Length; i++)
        {
            var info = LevelUpAttributtesInfo[i];
            var baseValue = GetTowerAttribute(ref data, info.TowerAttributeIndex);

            switch (info.SumType)
            {
                case SumType.Flat:
                    baseValue += info.Ammount;
                    break;

                case SumType.Percentage:
                    baseValue = baseValue + (baseValue * info.Ammount / 100);
                    break;
            }

            SetTowerAttribute(ref data, info.TowerAttributeIndex, baseValue);

        }
    }
}
