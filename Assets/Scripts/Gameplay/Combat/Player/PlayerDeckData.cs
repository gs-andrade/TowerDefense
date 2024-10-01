using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StarterDeck", menuName = "Custom/Deck/StarterDeck")]
public class PlayerDeckData : ScriptableObject
{
    [CardById]
    public List<int> Cards;
}


