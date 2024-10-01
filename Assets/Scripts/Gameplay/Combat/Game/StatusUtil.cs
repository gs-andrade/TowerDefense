using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class StatusUtil
{
    private static float DotTickDelay = 0.5f;
    private static int PoisonDamage = 5;

    private static List<TowerInstance> instances = new List<TowerInstance>();
    private static List<StatusType> statusTypeList = new List<StatusType>();
    private static List<StatusConfig> statusConfigList = new List<StatusConfig>();
    public static void TryApplyStatusAroundTheCaster(TowerInstance caster, List<StatusConfig> optionsToSearch, SkillOrStatusTrigger trigger)
    {
        instances.Clear();

        GetStatusConfigFromTriggerType(ref optionsToSearch, trigger);

        if (statusConfigList.Count == 0)
            return;

        for (int i = 0; i < statusConfigList.Count; i++)
        {
            var config = statusConfigList[i];

            var node = Grid.Instance.TryGetNode(caster.GetPosition());
            if (config.AllianceEffect == SpellAllianceEffect.Player || config.AllianceEffect == SpellAllianceEffect.Both)
                TargetAquisitionUtil.GetPlayerTowerInAdjacentNodes(node, ref instances);
            else if (config.AllianceEffect == SpellAllianceEffect.Enemy || config.AllianceEffect == SpellAllianceEffect.Both)
                TargetAquisitionUtil.GetEnemiesInAdjacentNodes(node, ref instances);

            ApplyStatusToMultipleTowers(ref instances, config.StatusType);
        }
    }

    private static List<StatusConfig> GetStatusConfigFromTriggerType(ref List<StatusConfig> optionsToSearch, SkillOrStatusTrigger trigger)
    {
        statusConfigList.Clear();
        for (int i = 0; i < optionsToSearch.Count; i++)
        {
            var opt = optionsToSearch[i];
            if (opt.StatusApplierTrigger == trigger)
                statusConfigList.Add(opt);
        }

        return statusConfigList;
    }

    public static List<StatusType> GetStatusFromTriggerType(ref List<StatusConfig> optionsToSearch, SkillOrStatusTrigger trigger)
    {
        statusTypeList.Clear();
        for (int i = 0; i < optionsToSearch.Count; i++)
        {
            var opt = optionsToSearch[i];
            if (opt.StatusApplierTrigger == trigger)
                statusTypeList.Add(opt.StatusType);
        }

        return statusTypeList;
    }

    public static void ApplyStatusToMultipleTowers(ref List<TowerInstance> towers, StatusType newStatus)
    {
        statusTypeList.Clear();
        statusTypeList.Add(newStatus);
        for (int i = 0; i < towers.Count; i++)
        {
            ApplyStatusToTower(ref towers[i].towerStatus, ref statusTypeList);
        }
    }

    public static void ApplyStatusToMultipleTowers(ref List<TowerInstance> towers, List<StatusType> newStatus)
    {
        for (int i = 0; i < towers.Count; i++)
        {
            ApplyStatusToTower(ref towers[i].towerStatus, ref newStatus);
        }
    }

    public static void ApplyStatusToTower(ref TowerInstance tower, ref DamageSettings settings)
    {
        ApplyStatusToTower(ref tower.towerStatus, ref settings.Status);
    }

    public static void ApplyStatusToTower(ref List<Status> towerStatus, ref List<StatusType> newStatus)
    {
        for (int i = 0; i < newStatus.Count; i++)
        {
            var newStatu = newStatus[i];
            bool found = false;

            for (int j = 0; j < towerStatus.Count; j++)
            {
                if (towerStatus[j].StatusType == newStatu)
                {
                    var towerStatu = towerStatus[j];
                    AddNewStatusCount(newStatu, ref towerStatu, ref towerStatus);
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Status aux = new Status();
                aux.StatusType = newStatu;
                AddNewStatusCount(newStatu, ref aux, ref towerStatus);
                towerStatus.Add(aux);
            }
        }
    }

    public static void ClearEffectsFromList(ref List<Status> towerStatus)
    {
        if (towerStatus == null)
            towerStatus = new List<Status>();

        for (int i = 0; i < towerStatus.Count; i++)
        {
            var status = towerStatus[i];
            status.Duration = 0;
        }
    }

    private static void AddNewStatusCount(StatusType statusType, ref Status statu, ref List<Status> towerStatus)
    {
        switch (statusType)
        {
            case StatusType.Poison:
                statu.Duration = 30f;
                break;

            case StatusType.Stun:
            case StatusType.Root:
                statu.Duration = 3f;
                break;

            case StatusType.Strong:
                SearchStatusToRemove(StatusType.Weak, ref towerStatus);
                statu.Duration = 30f;
                break;

            case StatusType.Weak:
                SearchStatusToRemove(StatusType.Strong, ref towerStatus);
                statu.Duration = 30f;
                break;

            case StatusType.Haste:
                SearchStatusToRemove(StatusType.Slow, ref towerStatus);
                statu.Duration = 30f;
                break;

            case StatusType.Slow:
                SearchStatusToRemove(StatusType.Haste, ref towerStatus);
                statu.Duration = 30f;
                break;
        }



        void SearchStatusToRemove(StatusType statusType, ref List<Status> towerStatus)
        {
            var status = FindStatus(statusType, ref towerStatus);
            if (status != null)
            {
                status.Duration = 0;
            }
        }
    }

    public static Status FindStatus(StatusType statusType, ref List<Status> towerStatus)
    {
        for (int i = 0; i < towerStatus.Count; i++)
        {
            if (towerStatus[i].StatusType == statusType)
                return towerStatus[i];
        }

        return null;
    }

    public static bool StatusConfigContainsTrigger(ref List<StatusConfig> statusConfigs, SkillOrStatusTrigger trigger)
    {
        for(int i =0; i < statusConfigs.Count; i++)
        {
            if (statusConfigs[i].StatusApplierTrigger == trigger)
                return true;
        }

        return false;
    }

    public static bool ContainStatusAndItsEffectIsActive(StatusType statusType, ref List<Status> towerStatus)
    {
        for (int i = 0; i < towerStatus.Count; i++)
        {
            var status = towerStatus[i];
            if (status.StatusType == statusType)
            {
                if (status.Duration > 0)
                    return true;
                else
                    return false;

            }
        }

        return false;
    }

    public static void UpdateTowerStatus(ref TowerInstance tower)
    {
        var status = tower.towerStatus;
        for (int i = 0; i < status.Count; i++)
        {
            var statu = status[i];
            switch (statu.StatusType)
            {
                case StatusType.Poison:
                    {
                        if (statu.Duration <= 0)
                            return;

                        statu.DelayForNextTick += Time.deltaTime;
                        if (statu.DelayForNextTick >= DotTickDelay)
                        {
                            statu.DelayForNextTick = 0;
                            tower.StatusDamageLife(PoisonDamage);
                        }
                        break;
                    }

                default:

                    if (statu.Duration <= 0)
                        return;

                    statu.Duration -= Time.deltaTime;

                    break;
            }
        }
    }
}


