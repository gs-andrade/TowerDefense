using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyTowerController 
{
    // public FadeCombatAndMap fadeCM;

    private TowerCollection dataCollection;
    private EnemyDeckData currentLevelData;
    private Wave waveCurrent;

    private int waveIndex;
    private float timeToNextWave;

    private int spawnMaxY;
    private int spawnStartX;
    private float[] delayToStartMoingPerLine;
    private int[] maxEnemysPerLine;

    private List<int> randomRollPool = new List<int>();

    private Queue<EnemyInstance> inactiveInstances = new Queue<EnemyInstance>();
    private List<EnemyInstance> activeInstances = new List<EnemyInstance>();

    private TowerInstance king;
    public void RestartCombat(TowerInstance king, TowerCollection data, EnemyDeckData enemyDeckData)
    {
        this.king = king;
        dataCollection = data;
        currentLevelData = enemyDeckData;

        waveIndex = -1;


        ClearEnemyInstances();

        InnerStartNewLevel();
        StartNextWave();
    }

    private void ClearEnemyInstances()
    {
        for (int i = 0; i < activeInstances.Count; i++)
        {
            PoolManager.Instance.ReturnToPool(activeInstances[i].Tower);
            inactiveInstances.Enqueue(activeInstances[i]);
        }

        activeInstances.Clear();
    }
    private void InnerStartNewLevel()
    {
        waveIndex = -1;
        spawnStartX = Grid.Instance.LineAmmount - 1;
        spawnMaxY = Grid.Instance.ColumnAmmount;

        delayToStartMoingPerLine = new float[spawnMaxY];
        maxEnemysPerLine = new int[spawnMaxY];
    }

    private void EndOfCombat()
    {
        /*if (!fadeCM.oncePerCombat)
        {
            fadeCM.oncePerCombat = true;
            fadeCM.StartMap();
        }*/
    }
    public void UpdateEnemyTower()
    {
        for (int i = 0; i < activeInstances.Count; i++)
        {
            var enemy = activeInstances[i];

            StatusUtil.UpdateTowerStatus(ref enemy.Tower);

            if (!enemy.Tower.IsAlive())
            {
                PoolManager.Instance.ReturnToPool(enemy.Tower);
                inactiveInstances.Enqueue(enemy);
                activeInstances.Remove(enemy);
                i--;
                continue;
            }

            enemy.CurrentNode = Grid.Instance.TryGetNode(enemy.Tower.cachedTransform.position);
            if (enemy.Tower.ProjectileType == ProjectileType.Reach)
            {
                TargetAquisitionUtil.GetEnemyTargetInRAnge(ref enemy.Target, enemy.Tower.Reach, enemy.CurrentNode);
            }
            else
            // if (enemy.Target == null || (enemy.Target != null && !enemy.Target.IsAlive()))
            {
                TargetAquisitionUtil.GetEnemyTargetInRAnge(ref enemy.Target, enemy.Tower.Reach, enemy.CurrentNode);
            }
            if (enemy.Target != null && !enemy.Target.IsAlive())
                enemy.Target = null;

            enemy.UpdateEnemyTower();
        }

       if (timeToNextWave > 0)
        {
            timeToNextWave -= Time.deltaTime;
            /*TextTimeToNextWave.text = timeToNextWave.ToString("0.00");
            ImageTimeToNextWave.fillAmount = timeToNextWave / waveCurrent.TimeBeforeNextWave;*/
        }
        else
        {
            //TextTimeToNextWave.text = "Completed";
            StartNextWave();
        }

    }

    public void StartNextWave()
    {
        waveIndex++;

        if (waveIndex >= currentLevelData.Waves.Count && activeInstances.Count == 0)
        {
            EndOfCombat();
            return;
        }

        if (waveIndex >= currentLevelData.Waves.Count)
            return;

      //  fadeCM.oncePerCombat = false;
        ResetDelaysToStartMoving();

        waveCurrent = currentLevelData.Waves[waveIndex];

        timeToNextWave = waveCurrent.TimeBeforeNextWave;

        var cards = waveCurrent.CardId;

        int totalNumberOfUnits = 0;
        for (int i = 0; i < cards.Count; i++)
        {
            totalNumberOfUnits += cards[i].Ammount;
        }

        int maxNumberOfUnitsPerLine = totalNumberOfUnits / 2;

        randomRollPool.Clear();

        for (int i = 0; i < spawnMaxY; i++)
            randomRollPool.Add(i);

        for (int i = 0; i < cards.Count; i++)
        {
            var enemyCard = dataCollection.GetCardById(cards[i].CardId);
            for (int j = 0; j < cards[i].Ammount; j++)
            {
                var poolIndex = Random.Range(0, randomRollPool.Count);

                int lineIndex = randomRollPool[poolIndex];

                delayToStartMoingPerLine[lineIndex] += 0.25f;

                maxEnemysPerLine[lineIndex]++;
                if (maxEnemysPerLine[lineIndex] >= maxNumberOfUnitsPerLine)
                    randomRollPool.Remove(lineIndex);

                SummonEnemyUnity(enemyCard as TowerData, delayToStartMoingPerLine[lineIndex], lineIndex);
            }
        }
    }

    private void ResetDelaysToStartMoving()
    {
        for (int i = 0; i < delayToStartMoingPerLine.Length; i++)
            delayToStartMoingPerLine[i] = 0;

        for (int i = 0; i < maxEnemysPerLine.Length; i++)
            maxEnemysPerLine[i] = 0;
    }

    private void SummonEnemyUnity(TowerData data, float delayToStartMoving, int keyY)
    {
        var tower = PoolManager.Instance.GetTowerInstace();
        var node = Grid.Instance.TryGetNode(spawnStartX, keyY);
        tower.transform.position = node.WorldPosition;

        EnemyInstance enemy = null;

        if (inactiveInstances.Count == 0)
        {
            enemy = new EnemyInstance();
        }
        else
        {
            enemy = inactiveInstances.Dequeue();
        }

        enemy.DelayToStartMoving = delayToStartMoving;
        enemy.FinalNode = Grid.Instance.TryGetNode(0, keyY);
        enemy.CurrentNode = node;
        enemy.Tower = tower;
        enemy.NodeSize = Grid.Instance.NodeSize;
        enemy.King = king;

        enemy.Target = null;
        enemy.ForcedTarget = null;

        tower.Setup(data, enemy);
        activeInstances.Add(enemy);

    }
}

public enum DebugOnStart
{
    Normal,
    Debug,
}
