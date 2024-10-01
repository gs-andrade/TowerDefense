using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatePreparationAwaitInput : IStatePreparation
{

    private TowerSlot draggedCard;
    public PreparationState GetPreparationStateType()
    {
        return PreparationState.AwaitInput;
    }

    public void OnEnterState()
    {
        TowerInventoryController.Instance.SetAllCardsToFullBackground();
    }

    public void OnExitState()
    {
        if(draggedCard != null)
            draggedCard.ToogleLevelUpButton(false);
    }

    public PreparationState OnUpdateState()
    {
        if (Input.GetMouseButtonDown(0))
        {
            var card = UIRaycaster.Instance.TryGetCard();
            if (card != null && card.GetCardData() != null)
            { 
                if (draggedCard != null)
                    draggedCard.ToogleLevelUpButton(false);

                draggedCard = card;
                TowerDragMouse.Instance.SetupAndEnable(card.GetCardData().GetColor());
                draggedCard.ToogleLevelUpButton(true);
            }
        }
        else if (draggedCard != null)
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            TowerDragMouse.Instance.UpdatePositon(mousePosition, Color.white);

            if (Input.GetMouseButtonUp(0))
            {
                TowerDragMouse.Instance.Toogle(false);

                var card = UIRaycaster.Instance.TryGetCard();
                if (card != null && card != draggedCard)
                {
                    draggedCard.ToogleLevelUpButton(false);
                    var auxData = card.GetCardData();
                    card.Setup(draggedCard.GetCardData());
                    draggedCard.Setup(auxData);
                    TowerInventoryController.Instance.SetAllCardsToFullBackground();
                }
            }
        }

        return PreparationState.AwaitInput;
    }


}
