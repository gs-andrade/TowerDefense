using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseData : ScriptableObject, ICard
{
    public int id = -1;
    [HideInInspector] public Alliance Alliance;
    [HideInInspector] public CardType CardType;

    [Header("Visual")]
    public string Name;
    public string Description;
    public Sprite Sprite;
    public Color Color;

    [Header("Identificadores")]
    public List<CardTag> Tags;
    public int Cost;
    public Faction Faction;
    public abstract T Clone<T>();
    public abstract CardType GetCardType();

    public abstract Color GetColor();

    public abstract int GetCost();

}
