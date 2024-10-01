using System.Collections.Generic;
using UnityEngine;

public class Node
{
    public readonly int KeyX;
    public readonly int KeyY;
    public readonly Vector2 WorldPosition;
    public GameObject NodeObject;
    public TowerInstance playerTowerInstance { private set; get; }
    private SpriteRenderer renderer;
    public Node(int keyX, int keyY, Vector2 worldPosition)
    {
        KeyX = keyX;
        KeyY = keyY;
        WorldPosition = worldPosition;
    }

    public void AddPlayerTowerInstance(TowerInstance instance)
    {
        playerTowerInstance = instance;
    }

    public void RemoveTowerInstance()
    {
        playerTowerInstance = null;
    }
    public bool IsNodeEmptyForPlayerTower()
    {
        return playerTowerInstance == null;
    }

    public void SetColor(Color color)
    {
        if (renderer == null)
            renderer = NodeObject.GetComponent<SpriteRenderer>();

        renderer.color = color;
    }
}

