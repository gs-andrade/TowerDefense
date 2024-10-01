using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//LEMBRETE: ISSO NÃO DEVERIA SER MONOBEHAVIOUR.
// REMOVER QUANTO TIVER POOL E NÃO PRECISAR MAIS
public class StatePlayerDraggingUnit : MonoBehaviour, IStatePlayer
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
        return StatePlayerType.DraggingUnit;
    }

    public StatePlayerType OnUpdateState()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        var currentNode = Grid.Instance.TryGetNode(mousePosition);

        var cardCost = dataHold.cardDragged.GetCardData().GetCost();

        bool enemyOnArea = false;

        if (currentNode != null)
            enemyOnArea = Physics2D.OverlapBox(currentNode.WorldPosition, Vector2.one / 2, 0);

        if (Input.GetMouseButtonUp(0))
        {
            TowerDragMouse.Instance.Toogle(false);
            Grid.Instance.ResetGridColor();
            lastNodeMouseOver = null;
            lastEnemyOnArea = false;

            bool validAreaToonstruct = currentNode != null && currentNode.IsNodeEmptyForPlayerTower() && !enemyOnArea;

            if (validAreaToonstruct && UIManaControl.Instance.CanMakeNextPlay(cardCost))
            {
                UIManaControl.Instance.DescreaseMana(cardCost);

                var tower = PoolManager.Instance.GetTowerInstace();

                tower.transform.position = currentNode.WorldPosition;

                PlayerTowerInstance towerInstancce = null;

                if (dataHold.inactiveInstaces.Count == 0)
                {
                    towerInstancce = new PlayerTowerInstance();
                }
                else
                {
                    towerInstancce = dataHold.inactiveInstaces.Dequeue();
                }

                towerInstancce.StartNode = currentNode;
                towerInstancce.Tower = tower;
                towerInstancce.Target = null;

                tower.Setup(dataHold.cardDragged.GetCardData(), towerInstancce);

                dataHold.activeInstances.Add(towerInstancce);

                dataHold.cardDragged = null;

                currentNode.AddPlayerTowerInstance(tower);
            }

            return StatePlayerType.AwaitInput;
        }
        else
        {
            Color areaColor = enemyOnArea ? Color.red : Color.green;

            if (lastNodeMouseOver != currentNode || lastEnemyOnArea != enemyOnArea)
            {
                Grid.Instance.ResetGridColor();

                lastNodeMouseOver = currentNode;
                lastEnemyOnArea = enemyOnArea;

                var unit = dataHold.cardDragged.GetCardData() as TowerData;

                if (lastNodeMouseOver != null && !enemyOnArea)
                {
                    if (unit.ProjectileType == ProjectileType.Reach)
                        Grid.Instance.SetColorFromNodesAroundWithDiagonals(unit.Reach, currentNode);
                    else
                        Grid.Instance.SetColorFromNodesAround(unit.Reach, currentNode);
                }
            }

            TowerDragMouse.Instance.UpdatePositon(mousePosition, areaColor);
        }

        return StatePlayerType.DraggingUnit;
    }
}
