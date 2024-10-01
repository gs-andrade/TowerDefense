using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "EnemyLevelData", menuName = "Custom/Deck/EnemyLevelData")]
public class EnemyDeckData : ScriptableObject
{
    public List<Wave> Waves;
}


[System.Serializable]
public class Wave
{
    public float TimeBeforeNextWave;
    public List<EnemyToSpawn> CardId;
}

[System.Serializable]
public class EnemyToSpawn
{
    public int Ammount;
    [CardById]
    public int CardId;
}