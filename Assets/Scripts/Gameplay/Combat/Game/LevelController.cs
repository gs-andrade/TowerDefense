using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelController : MonoBehaviour
{
    public EnemyDeckData DebugData;

    private TowerCollection dataCollection;
    private PlayerTowerController playerTowerController;
    private EnemyTowerController enemyTowerController;
    private PreparationController preparationController;

    private Grid grid;
    private PoolManager poolManager;

    private bool paused;

    [SerializeField]
    private GameState state;

    private void Awake()
    {
        state = GameState.OnEnterCombatState;

        dataCollection = Resources.Load<TowerCollection>("Collections/TowerCollection");

        enemyTowerController = new EnemyTowerController();
        preparationController = new PreparationController();

        playerTowerController = GetComponentInChildren<PlayerTowerController>();

        CreateEssentialManagers();

    }

    private void CreateEssentialManagers()
    {
        CreateEssentials<PoolManager>("Prefab/PoolManager", ref poolManager).Setup();
        CreateEssentials<Grid>("Prefab/Grid", ref grid).Setup();
    }

    private T CreateEssentials<T>(string path, ref T manager)
    {
        var prefab = Instantiate(Resources.Load(path, typeof(GameObject))) as GameObject;
        manager = Instantiate(prefab, transform).GetComponent<T>();
        return manager;
    }

    private void Start()
    {
        playerTowerController.Setup();
    }

    public void StateCombat()
    {
        this.state = GameState.OnEnterCombatState;
    }

    private void Update()
    {
        switch (state)
        {
            case GameState.OnEnterCombatState:
                {
                    TooglePause(true);
                    playerTowerController.RestartCombat();
                    enemyTowerController.RestartCombat(playerTowerController.GetKing(), dataCollection, DebugData);
                    UIManaControl.Instance.RestartBattle();
                    ProjectileController.RestartBattle();
                    
                    state = GameState.CombatUpdate;
                    break;
                }


            case GameState.CombatUpdate:
                {
                    if (!paused)
                    {
                        playerTowerController.UpdatePlayer();
                        enemyTowerController.UpdateEnemyTower();
                        ProjectileController.UpdateProjectiles();
                    }

                    if (Input.GetKeyDown(KeyCode.Space))
                    {
                        TooglePause();
                    }

                    break;
                }


            case GameState.OnEnterPreparation:
                {
                    state = GameState.PreparationUpdate;
                    break;
                }

            case GameState.PreparationUpdate:
                {
                    preparationController.UpdatePreparation();
                    break;
                }
       }
    }

    public void TooglePause(bool toogle)
    {
        paused = toogle;

        if (paused)
            Time.timeScale = 0;
        else
            Time.timeScale = 1;
    }
    public void TooglePause()
    {
        paused = !paused;
        TooglePause(paused);
    }

}

public enum GameState
{
    OnEnterCombatState,
    CombatUpdate,
    OnEnterPreparation,
    PreparationUpdate,
}

