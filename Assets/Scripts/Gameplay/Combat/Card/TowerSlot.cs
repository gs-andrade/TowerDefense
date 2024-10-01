using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TowerSlot : MonoBehaviour
{
    public int Index;
    public Image BackgroundFill;
    public Image SpriteImage;
    public Text CardName;
    public Text CostText;
    public Sprite EmptySprite;
    public GameObject LevelUpButton;

    private Color halfFillColor;

    public ICard cardData;
    public void Setup(ICard data)
    {
        if (data == null)
        {
            CostText.text = "??";
            CardName.text = "Empty";
            SpriteImage.sprite = EmptySprite;

            cardData = null;
            return;
        }

        cardData = data;
        CostText.text = data.GetCost().ToString();

        var cardColor = data.GetColor();
        halfFillColor = new Color(cardColor.r, cardColor.g, cardColor.b, 0.5f);

        var baseData = data as BaseData;
        SpriteImage.sprite = baseData.Sprite;
        CardName.text = baseData.Name;

        ToogleLevelUpButton(false);
    }

    public void UpdateCard(float currentMana)
    {
        if (cardData != null)
        {
            if (currentMana < cardData.GetCost())
            {
                BackgroundFill.color = halfFillColor;
                BackgroundFill.fillAmount = currentMana / cardData.GetCost();
            }
            else
            {
                BackgroundFill.color = cardData.GetColor();
                BackgroundFill.fillAmount = 1;
            }
        }
        else
        {
            BackgroundFill.color = Color.black;
            BackgroundFill.fillAmount = 1;
        }
    }

    public ICard GetCardData()
    {
        return cardData;
    }

    public void ToogleLevelUpButton(bool toogle)
    {
        if (toogle && !LevelUpController.Instance.CanLevelUp(ref cardData))
            return;

        LevelUpButton.SetActive(toogle);
    }
    public void TryLevelUp()
    {
        if (cardData != null)
        {
            LevelUpController.Instance.SetTower(this);
        }
    }
}
