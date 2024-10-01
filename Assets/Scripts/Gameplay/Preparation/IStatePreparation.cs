using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IStatePreparation 
{
    PreparationState GetPreparationStateType();
    void OnEnterState();
    PreparationState OnUpdateState();
    void OnExitState();


}
