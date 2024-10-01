using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpController : MonoBehaviour
{
    public static LevelUpController Instance;
    public GameObject Panel;
    public LevelUpCollection LevelUpCollection;

    private TowerSlot selectedSlot;

    private UILevelUpInfo[] levelUpInfo;

    private List<LevelUpTowerBase> levelUpTowerListRandomized = new List<LevelUpTowerBase>();
    private List<TowerData> towerListOptions = new List<TowerData>();
    public void Awake()
    {
        if (Instance == null)
            Instance = this;

        if (Instance != this)
            Destroy(this);

        levelUpInfo = GetComponentsInChildren<UILevelUpInfo>(true);
    }

    public void Toogle(bool toogle)
    {
        Panel.SetActive(toogle);
    }

    public bool CanLevelUp(ref ICard card)
    {
        if(card.GetCardType() == CardType.Unit)
        {
            var tower = card as TowerData;
            if (tower.Level >= 3)
                return false;
        }

        return true;
    }

    public void SetTower(TowerSlot slot)
    {
        selectedSlot = slot;

        if (slot.cardData.GetCardType() == CardType.Unit)
        {
            RefreshPanelVisualForTowers(slot.cardData as TowerData);
        }
        else if (slot.cardData.GetCardType() == CardType.Spell)
        {

        }
     
        Toogle(true);
    }

    public void SelectLevelUp(int index)
    {
        selectedSlot.Setup(towerListOptions[index]);
        Toogle(false);
    }

    private void RefreshPanelVisualForTowers(TowerData towerData)
    {
        towerListOptions.Clear();

        LevelUpCollection.GenerateRandomList(Rarity.Bronze, towerData.Level, ref levelUpTowerListRandomized);

        for(int i = 0; i < levelUpInfo.Length; i++)
        {
            levelUpInfo[i].SetIndex(i);

            var newTower = towerData.Clone<TowerData>();
            newTower.Level += 1;

            int randomIndex = Random.Range(0, levelUpTowerListRandomized.Count);
            LevelUpTowerBase levelUpBonus = levelUpTowerListRandomized[randomIndex];
            levelUpTowerListRandomized.RemoveAt(randomIndex);

            levelUpBonus.LevelUpTower(ref newTower);

            levelUpInfo[i].ShowTowerData(ref newTower, ref towerData, levelUpBonus.Description);

            towerListOptions.Add(newTower);
        }
    }

}
