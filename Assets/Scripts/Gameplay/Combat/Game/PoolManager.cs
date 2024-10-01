using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance;
    public TowerProjectile ProjectilePrefab;
    public TowerInstance TowerPrefab;

    private Pool<TowerProjectile> poolProjectile;
    private Pool<TowerInstance> poolTower;
    public void Setup()
    {
        if (Instance == null)
            Instance = this;

        if (Instance != this)
            Destroy(this);

        poolProjectile = new Pool<TowerProjectile>(10, ProjectilePrefab, transform.GetChild(0));
        poolTower = new Pool<TowerInstance>(10, TowerPrefab, transform.GetChild(1));
    }

    public TowerInstance GetTowerInstace()
    {
        return poolTower.GetInstance();
    }

    public TowerProjectile GetProjectileInstance()
    {
        return poolProjectile.GetInstance();
    }

    public void ReturnToPool(TowerInstance instance)
    {
        instance.transform.position = new Vector2(-100, -100);
        poolTower.AddToPool(instance);
    }

    public void ReturnToPool(TowerProjectile instance) 
    {
        instance.transform.position = new Vector2(-100, -100);
        poolProjectile.AddToPool(instance);
    }

    
}



