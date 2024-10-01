using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IStatePlayer 
{
    StatePlayerType GetStatePlayerType();
    void SetupDataReference(PlayerDataHold dataHold);
    StatePlayerType OnUpdateState();
}
