using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICardStatsInfo : MonoBehaviour
{
    public TowerAttributeIndex AttributeIndex;
    public Image Icon;
    public TextMeshProUGUI TextStat;

    public void SetStat(float attribute)
    {
        TextStat.text = attribute.ToString();
    }

    public void SetColor(Color color)
    {
        TextStat.color = color;
    }

}

public enum TowerAttributeIndex
{
    Life = 0,
    Attack = 1,
    Range = 2,
    Speed = 3,
    Movement = 4,
    Armor = 5,
}


