using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UILevelUpInfo : MonoBehaviour
{
    [Header("Card")]
    public Image CardImage;
    public TextMeshProUGUI CardName;
    public TextMeshProUGUI CardDescription;
    public TextMeshProUGUI LevelUpDescriptionText;

    private UICardStatsInfo[] attributesInfo;

    public int Index { get; private set; }
    public void SetIndex(int index)
    {
        Index = index;
    }
    private void ShowGenericCardInfo(string name, string description, Sprite sprite, string levelUpDescription)
    {
        CardImage.sprite = sprite;
        CardName.text = name;
        CardDescription.text = description;
        LevelUpDescriptionText.text = levelUpDescription;
    }

    private void GetReferences()
    {
        if (attributesInfo == null)
            attributesInfo = GetComponentsInChildren<UICardStatsInfo>(true);
    }

    public void SelectLevelUp()
    {
        LevelUpController.Instance.SelectLevelUp(Index);
    }
    public void ShowSpellData(SpellData data)
    {
        GetReferences();

        ShowGenericCardInfo(data.Name, data.Description, data.Sprite, data.Description);
    }
    public void ShowTowerData(ref TowerData newTower, ref TowerData oldTower, string levelUpDescription)
    {
        GetReferences();

        ShowGenericCardInfo(newTower.Name, newTower.Description, newTower.Sprite, levelUpDescription);

        for (int i = 0; i < attributesInfo.Length; i++)
        {
            var attribute = attributesInfo[i];

            Color textColor = Color.white;

            float newAttribute = TowerUtil.GetTowerAttribute(ref newTower, attribute.AttributeIndex);
            float oldAttribute = TowerUtil.GetTowerAttribute(ref oldTower, attribute.AttributeIndex);

            if (newAttribute > oldAttribute)
                textColor = Color.green;
            else if (newAttribute < oldAttribute)
                textColor = Color.red;

            attribute.SetStat(newAttribute);
            attribute.SetColor(textColor);
        }

    }
}
