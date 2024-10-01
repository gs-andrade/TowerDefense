using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDataHold : MonoBehaviour, IInstace
{
    [Header("Game References")]
    public UILifeControl PlayerLifeInfo;
    public GameObject TowerProjectilePrefab;
    public TowerData KingTowerData;

    [HideInInspector]
    public TowerSlot cardDragged;

    [HideInInspector]
    public List<PlayerTowerInstance> activeInstances = new List<PlayerTowerInstance>();
    [HideInInspector]
    public Queue<PlayerTowerInstance> inactiveInstaces = new Queue<PlayerTowerInstance>();
    public TowerInventoryController cardsInHand { get; private set; }
    public TowerInstance king { get; private set; }
    public PlayerTowerInstance kingPlayerTowerInstance { get; private set; }

    public void ForceTarget(IDamagable target)
    {
        
    }

    public Node GetCurrentNode()
    {
        return kingPlayerTowerInstance.StartNode;
    }

    public void OnTakeDamage(IDamagable damager)
    {
        PlayerLifeInfo.UpdateLife(king.LifeCurrent);
    }

    public void Setup()
    {
        cardsInHand = GetComponentInChildren<TowerInventoryController>();

        CreatTowerKing();
    }

    private void CreatTowerKing()
    {
        var tower = PoolManager.Instance.GetTowerInstace();
        var node = Grid.Instance.TryGetNode(0, 2);

        tower.transform.position = node.WorldPosition;

        kingPlayerTowerInstance = new PlayerTowerInstance
        {
            StartNode = node,
            Tower = tower,
        };

        tower.Setup(KingTowerData, this);

        king = tower;
        king.LifeBarRenderer.enabled = false;

        PlayerLifeInfo.Setup(king.lifeTotal);
    }
}
