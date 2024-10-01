using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TowerDragMouse : MonoBehaviour
{
    public static TowerDragMouse Instance;

    public SpriteRenderer towerRenderer;
    public SpriteRenderer AreaRenderer;
    private Transform cachedTf;

    private void Awake()
    {
        cachedTf = transform;

        if (Instance == null)
            Instance = this;

        if (Instance != this)
            Destroy(this);
    }
    public void SetupAndEnable(Color color)
    {
        towerRenderer.color = color;

        Toogle(true);
    }

    public void UpdatePositon(Vector2 position, Color AreaColor)
    {
        cachedTf.position = position;
        AreaRenderer.color = AreaColor; 
    }


    public void Toogle(bool toogle)
    {
        gameObject.SetActive(toogle);
    }
}
