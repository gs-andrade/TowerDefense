using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatePlayerAwaitInput : IStatePlayer
{
    private PlayerDataHold dataHold;
    public StatePlayerType GetStatePlayerType()
    {
        return StatePlayerType.AwaitInput;
    }

    public StatePlayerType OnUpdateState()
    {
        if (Input.GetMouseButtonDown(0))
        {
            var cardDragged = UIRaycaster.Instance.TryGetCard();

            if (cardDragged != null && cardDragged.GetCardData() != null && UIManaControl.Instance.CanMakeNextPlay(cardDragged.GetCardData().GetCost()))
            {
                TowerDragMouse.Instance.SetupAndEnable(cardDragged.GetCardData().GetColor());
                dataHold.cardDragged = cardDragged;

                var cardType = cardDragged.GetCardData().GetCardType();
                if (cardType == CardType.Unit)
                    return StatePlayerType.DraggingUnit;
                else if (cardType == CardType.Spell)
                    return StatePlayerType.DraggingSpell;
            }
        }

        return StatePlayerType.AwaitInput;
    }

    public void SetupDataReference(PlayerDataHold dataHold)
    {
        this.dataHold = dataHold;
    }
}
