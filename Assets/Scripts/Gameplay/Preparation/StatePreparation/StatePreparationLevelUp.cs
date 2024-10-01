using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatePreparationLevelUp : IStatePreparation
{
    public PreparationState GetPreparationStateType()
    {
        return PreparationState.LevelUp;
    }

    public void OnEnterState()
    {
        LevelUpController.Instance.Toogle(true);
    }

    public void OnExitState()
    {
        LevelUpController.Instance.Toogle(false);
    }

    public PreparationState OnUpdateState()
    {
        if (Input.GetMouseButtonDown(0))
        {
            var card = UIRaycaster.Instance.TryGetCard();
            if (card != null && card.GetCardData() != null)
            {

            }
        }

        return PreparationState.LevelUp;
    }
}
