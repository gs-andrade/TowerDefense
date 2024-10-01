using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TowerInventoryController : MonoBehaviour
{
    public static TowerInventoryController Instance;
    public TowerCollection TowerCollection;
    public PlayerDeckData PlayerDeckData;
    public int CardsInHandAmmount = 6;

    [Header("Cards In Bench")]
    public Transform TowerInventoryHolder;
    public GameObject TowerSlotPrefab;

    private List<TowerSlot> towerSlots = new List<TowerSlot>();

    private void Awake()
    {
        if (Instance == null)
            Instance = this;

        if (Instance != this)
            Destroy(this);

        TowerCollection.Setup();

        for (int i = 0; i < towerSlots.Count; i++)
            towerSlots[i].gameObject.SetActive(false);

        for (int i = 0; i < CardsInHandAmmount; i++)
        {
            var newCard = Instantiate(TowerSlotPrefab, TowerInventoryHolder).GetComponentInChildren<TowerSlot>();
            towerSlots.Add(newCard);

            if (PlayerDeckData.Cards.Count > i)
            {
                var cardInfo = PlayerDeckData.Cards[i];

                var cardData = TowerCollection.GetCardById(cardInfo);

                if (cardData.GetCardType() == CardType.Unit)
                {
                    newCard.Setup(cardData.Clone<TowerData>());
                }
                else 
                    newCard.Setup(cardData);
            }
        }

        SetAllCardsToFullBackground();
    }

    public void UpdateCardsInHand(float currentMana)
    {
        for (int i = 0; i < towerSlots.Count; i++)
            towerSlots[i].UpdateCard(currentMana);
    }

    public void SetAllCardsToFullBackground()
    {
        for (int i = 0; i < towerSlots.Count; i++)
            towerSlots[i].UpdateCard(100);
    }
}
