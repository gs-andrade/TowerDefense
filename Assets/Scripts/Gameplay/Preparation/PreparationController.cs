using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PreparationController 
{

    private IStatePreparation currentPreparationState;

    private IStatePreparation[] states = new IStatePreparation[]
    {
        new StatePreparationAwaitInput(),
        new StatePreparationLevelUp(),
    };

    private void Start()
    {
        ChangeState(PreparationState.AwaitInput);
    }

    private void ChangeState(PreparationState nextState)
    {
        if (currentPreparationState != null)
            currentPreparationState.OnExitState();

        for (int i = 0; i < states.Length; i++)
        {
            if (states[i].GetPreparationStateType() == nextState)
            {
                currentPreparationState = states[i];
                break;
            }
        }

        currentPreparationState.OnEnterState();
    }

    public void UpdatePreparation()
    {
        var newState = currentPreparationState.OnUpdateState();

        if (newState != currentPreparationState.GetPreparationStateType())
            ChangeState(newState);
    }

    /*public void TryLevelUpTower(ref ICard cardData)
    {
        LevelUpController.Instance.SetTower(ref cardData);
    }*/

}

public enum PreparationState
{
    AwaitInput,
    LevelUp,
}

