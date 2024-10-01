using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTowerController : MonoBehaviour
{
    public static PlayerTowerController Instance;

    private IStatePlayer currentStatePlayer;

    private IStatePlayer[] states = new IStatePlayer[]
    {
        new StatePlayerAwaitInput(),
        new StatePlayerDraggingUnit(),
        new StatePlayerDraggingSpell(),
    };

    private PlayerDataHold playerDataHold;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;

        if (Instance != this)
            Destroy(this);
    }
    public void Setup()
    {
        playerDataHold = GetComponent<PlayerDataHold>();
        playerDataHold.Setup();

        for (int i = 0; i < states.Length; i++)
        {
            states[i].SetupDataReference(playerDataHold);
        }

        ChangeState(StatePlayerType.AwaitInput);
    }

    public void RestartCombat()
    {
        var instances = playerDataHold.activeInstances;
        for (int i = 0; i < instances.Count; i++)
        {
            ReturnTowerInstanceToPool(instances[i]);
            i--;
            continue;
        }
    }

    private void ReturnTowerInstanceToPool(PlayerTowerInstance instance)
    {
        instance.RemoveSelFromNode();
        PoolManager.Instance.ReturnToPool(instance.Tower);
        playerDataHold.inactiveInstaces.Enqueue(instance);
        playerDataHold.activeInstances.Remove(instance);
    }

    public StatePlayerType GetPlayerState()
    {
        if (currentStatePlayer == null)
            return StatePlayerType.AwaitInput;

        return currentStatePlayer.GetStatePlayerType();
    }

    public void UpdatePlayer()
    {
        UIManaControl.Instance.UpdateMana();
        UpdateTowerInstances();
        TowerInventoryController.Instance.UpdateCardsInHand(UIManaControl.Instance.GetCurrentMana());
        UpdateCharacters();
    }

    public TowerInstance GetKing()
    {
        return playerDataHold.king;
    }

    private void UpdateTowerInstances()
    {
        var instances = playerDataHold.activeInstances;
        var grid = Grid.Instance;

        for (int i = 0; i < instances.Count; i++)
        {
            var instance = instances[i];
            if (!instance.Tower.IsAlive())
            {
                ReturnTowerInstanceToPool(instance);
                i--;
                continue;
            }

            var target = instance.Target;

            if (target == null)
            {
                if (instance.Tower.ProjectileType == ProjectileType.Reach)
                {
                    TargetAquisitionUtil.GetPlayerTargetInRangeWithDiagonal(ref instance.Target, instance.Tower.Reach, instance.StartNode);
                }
                else
                {
                    TargetAquisitionUtil.GetPlayerTargetInRange(ref instance.Target, instance.Tower.Reach, instance.StartNode);
                }

                if (instance.Target != null)
                {
                    if (Vector2.Distance(instance.Target.GetPosition(), instance.Tower.GetPosition()) > (instance.Tower.Reach + 1) * grid.NodeSize)
                    {
                        instance.Target = null;
                    }
                }
            }
            else
            {
                if (!target.IsAlive())
                {
                    instance.Target = null;
                }
                else
                {
                    var node = grid.TryGetNode(target.GetPosition());
                    if (node.KeyX < instance.StartNode.KeyX || !target.IsAlive())
                        instance.Target = null;
                }
            }

            instance.UpdatePlayerTower();


        }
    }

    private void ChangeState(StatePlayerType nextState)
    {
        /* if (currentStatePlayer != null)
             currentStatePlayer.OnExitState();*/

        for (int i = 0; i < states.Length; i++)
        {
            if (states[i].GetStatePlayerType() == nextState)
            {
                currentStatePlayer = states[i];
                break;
            }
        }

        /* currentStatePlayer.OnEnterState();*/
    }

    public void UpdateCharacters()
    {
        var newState = currentStatePlayer.OnUpdateState();

        if (newState != currentStatePlayer.GetStatePlayerType())
            ChangeState(newState);
    }
}

public enum StatePlayerType
{
    AwaitInput,
    DraggingUnit,
    DraggingSpell,
}