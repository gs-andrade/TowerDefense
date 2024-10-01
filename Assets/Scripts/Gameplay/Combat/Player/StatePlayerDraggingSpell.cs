using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatePlayerDraggingSpell : IStatePlayer
{
    private PlayerDataHold dataHold;
    private Node lastNodeMouseOver;
    private bool lastEnemyOnArea;

    public void SetupDataReference(PlayerDataHold dataHold)
    {
        this.dataHold = dataHold;
    }


    public StatePlayerType GetStatePlayerType()
    {
        return StatePlayerType.DraggingSpell;
    }

    public StatePlayerType OnUpdateState()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        var currentNode = Grid.Instance.TryGetNode(mousePosition);

        var cardCost = dataHold.cardDragged.GetCardData().GetCost();

        var spell = dataHold.cardDragged.GetCardData() as SpellData;

        if (Input.GetMouseButtonUp(0))
        {
            TowerDragMouse.Instance.Toogle(false);
            Grid.Instance.ResetGridColor();
            lastNodeMouseOver = null;

            bool validAreaToUseSpell = currentNode != null;

            if (validAreaToUseSpell && UIManaControl.Instance.CanMakeNextPlay(cardCost))
            {
                UIManaControl.Instance.DescreaseMana(cardCost);
                spell.CastSpell(currentNode);
            }

            return StatePlayerType.AwaitInput;
        }
        else
        {
            Color areaColor = Color.green;

            if (lastNodeMouseOver != currentNode)
            {
                Grid.Instance.ResetGridColor();

                lastNodeMouseOver = currentNode;


                if (lastNodeMouseOver != null)
                {
                    switch (spell.SpellTargetSelection)
                    {
                        case SpellTargetSelection.SingleSquare:
                            {
                                currentNode.SetColor(Color.green);
                                break;
                            }
                        case SpellTargetSelection.Cross:
                            {
                                Grid.Instance.SetColorFromNodesAround(1, currentNode);
                                break;
                            }
                    }
                }
            }

            TowerDragMouse.Instance.UpdatePositon(mousePosition, areaColor);
        }

        return StatePlayerType.DraggingSpell;
    }
}