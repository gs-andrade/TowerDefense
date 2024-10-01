using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICard 
{
    public CardType GetCardType();
    public int GetCost();
    public Color GetColor();

    public T Clone<T>();
}


public enum CardType
{
    Unit,
    Spell,
}