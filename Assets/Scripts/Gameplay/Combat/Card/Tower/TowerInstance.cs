using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerInstance : MonoBehaviour, IDamagable
{
    public SpriteRenderer LifeBarRenderer;
    public string Name { get; private set; }
    public string Description { get; private set; }
    public Sprite Sprite { get; private set; }

    [Header("Defensive")]
    public float lifeTotal;
    public float LifeCurrent;
    public int Armor;

    [Header("Offensive")]
    public int AttackPower;
    public float AttackSpeed;
    public int Reach;

    [Header("Utility")]
    public int Cost;
    public Faction Faction;
    public float MoveSpeed;
    public ProjectileType ProjectileType;
    public List<CardTag> TowerTag = new List<CardTag>();

    public float attackCooldown;
    public Alliance alliance { private set; get; }
    public Transform cachedTransform { private set; get; }
    public IInstace parentInstance { private set; get; }

    private Animator animator;

    private int hiddenAttackCounter = 0;


    private List<StatusConfig> statusConfig = new List<StatusConfig>();
    [HideInInspector]
    public List<SkillConfig> skillConfig = new List<SkillConfig>();

    private DamageSettings towerDamageSettings = new DamageSettings();
    private ProjectileSettings projectileSettings = new ProjectileSettings();

    [HideInInspector()]
    public List<Status> towerStatus = new List<Status>();

    public void Setup(ICard cardData, IInstace parentInstance)
    {
        Setup(cardData as TowerData, parentInstance);
    }
    public void Setup(TowerData cardBase, IInstace parentInstance)
    {
        Name = cardBase.Name;
        Description = cardBase.Description;
        Sprite = cardBase.Sprite;

        lifeTotal = cardBase.Life;
        LifeCurrent = lifeTotal;
        Armor = cardBase.Armor;

        AttackPower = cardBase.AttackPower;
        AttackSpeed = cardBase.AttackSpeed;
        Reach = cardBase.Reach;
        Faction = cardBase.Faction;
        MoveSpeed = cardBase.MoveSpeed;
        cachedTransform = transform;
        Cost = cardBase.Cost;
        ProjectileType = cardBase.ProjectileType;

        attackCooldown = 0;
        hiddenAttackCounter = 0;

        alliance = cardBase.Alliance;

        if (alliance == Alliance.Player)
        {
            cachedTransform.localScale = new Vector3(1, 1, 1);
            gameObject.layer = LayerMask.NameToLayer("Player");
        }
        else
        {
            cachedTransform.localScale = new Vector3(-1, 1, 1);
            gameObject.layer = LayerMask.NameToLayer("Enemy");
        }


        if (cardBase.AnimatorController != null)
        {
            animator = GetComponent<Animator>();
            animator.runtimeAnimatorController = cardBase.AnimatorController;
        }
        else
            GetComponent<SpriteRenderer>().color = cardBase.Color;

        this.parentInstance = parentInstance;

        TowerUtil.CopyList(ref statusConfig, cardBase.StatusConfig);
        TowerUtil.CopyList(ref TowerTag, cardBase.Tags);
        TowerUtil.CopyList(ref skillConfig, cardBase.SkillConfigs);

        StatusUtil.ClearEffectsFromList(ref towerStatus);
        StatusUtil.TryApplyStatusAroundTheCaster(this, statusConfig, SkillOrStatusTrigger.OnPlay);

        SkillUtil.TryToUseSkill(this, SkillOrStatusTrigger.OnPlay);

        UpdateLifeBar();
    }

    public void AttackTarget(IDamagable target)
    {
        if (animator != null)
            animator.SetTrigger("attack");

        ProjectileController.ActiveNewProjectile(GetDamageSettings(), GetProjectileSettings(target));
        attackCooldown = 1 / GetAttackSpeedWitBuff();
        hiddenAttackCounter++;
    }

    public DamageSettings GetDamageSettings()
    {
        towerDamageSettings.Attacker = this;
        towerDamageSettings.Damage = GetAttackPowerWithBuffs();

        TryActiveStatusOnAttack();
        TryTriggetSkillOnAttack();

        return towerDamageSettings;
    }

    private void TryTriggetSkillOnAttack()
    {
        if (skillConfig.Count == 0)
            return;

        TryUseSkill(SkillOrStatusTrigger.OnAttack);
        switch (hiddenAttackCounter)
        {
            case 3:
                TryUseSkill(SkillOrStatusTrigger.ThirdAttack);
                break;

            case 5:
                TryUseSkill(SkillOrStatusTrigger.FifthAttack);
                break;

            case 10:
                TryUseSkill(SkillOrStatusTrigger.TenthAttack);
                break;
        }

        void TryUseSkill(SkillOrStatusTrigger effectTrigger)
        {
            SkillUtil.TryToUseSkill(this, effectTrigger);
        }

    }
    private void TryActiveStatusOnAttack()
    {
        if (statusConfig.Count == 0)
            return;

        bool found = false;
        switch (hiddenAttackCounter)
        {
            case 3:
                found = TryAddStatusToAttack(SkillOrStatusTrigger.ThirdAttack);
                break;

            case 5:
                found = TryAddStatusToAttack(SkillOrStatusTrigger.FifthAttack);
                break;

            case 10:
                hiddenAttackCounter = 0;
                found = TryAddStatusToAttack(SkillOrStatusTrigger.TenthAttack);
                break;
        }

        if (!found)
            TryAddStatusToAttack(SkillOrStatusTrigger.OnAttack);

        bool TryAddStatusToAttack(SkillOrStatusTrigger trigger)
        {
            if (StatusUtil.StatusConfigContainsTrigger(ref statusConfig, trigger))
            {
                TowerUtil.CopyList(ref towerDamageSettings.Status,
                 StatusUtil.GetStatusFromTriggerType(ref statusConfig, trigger));
                return true;
            }

            return false;
        }

    }
    public ProjectileSettings GetProjectileSettings(IDamagable target)
    {
        projectileSettings.Damagable = target;
        projectileSettings.Target = target.GetTransform();
        projectileSettings.ProjectileType = ProjectileType;
        projectileSettings.StartPosition = cachedTransform.position;

        return projectileSettings;
    }

    public void StatusDamageLife(float damage)
    {
        LifeCurrent -= damage;
        CheckIfIsAliveAfterDamage();
        UpdateLifeBar();
    }
    public void TakeDamage(DamageSettings damageSettings)
    {
        if (!IsAlive())
            return;

        int finalDamage = damageSettings.Damage - Armor;

        if (finalDamage <= 0)
            finalDamage = 1;

        LifeCurrent -= finalDamage;

        if (!IsAlive() && damageSettings.Attacker != null)
        {
           TowerInstance attackerTower = damageSettings.Attacker as TowerInstance;
            if (attackerTower != null)
            {
                SkillUtil.TryToUseSkill(attackerTower, SkillOrStatusTrigger.OnKill);
                Debug.Log("TriggerOnKillEffect");
            }
        }


        UpdateLifeBar();

        CheckIfIsAliveAfterDamage();

        if (damageSettings.Status != null)
            StatusUtil.ApplyStatusToTower(ref towerStatus, ref damageSettings.Status);

        parentInstance.OnTakeDamage(damageSettings.Attacker);
    }

    private void CheckIfIsAliveAfterDamage()
    {
        if (LifeCurrent <= 0)
        {
            LifeCurrent = 0;
            gameObject.SetActive(false);
            transform.position = new Vector2(-100, -100);
            /*if (alliance == Alliance.Enemy)
                UIManaControl.Instance.IncreaseMana(Cost);*/

        }
    }

    private void UpdateLifeBar()
    {
        float lifePercentage = (float)LifeCurrent / lifeTotal;
        LifeBarRenderer.transform.localScale = new Vector3(lifePercentage, 0.3f, 1);
    }

    public Alliance GetAlliance()
    {
        return alliance;
    }

    public bool IsAlive()
    {
        return LifeCurrent > 0;
    }

    public bool CanAttack()
    {
        for (int i = 0; i < towerStatus.Count; i++)
        {
            switch (towerStatus[i].StatusType)
            {
                case StatusType.Stun:
                    {
                        if (towerStatus[i].Duration > 0)
                            return false;
                    }
                    break;
            }
        }

        return true;
    }

    public bool CanMove()
    {
        for (int i = 0; i < towerStatus.Count; i++)
        {
            switch (towerStatus[i].StatusType)
            {
                case StatusType.Root:
                case StatusType.Stun:
                    {
                        if (towerStatus[i].Duration > 0)
                            return false;
                    }
                    break;
            }
        }

        return true;
    }

    public Vector2 GetPosition()
    {
        return cachedTransform.position;
    }

    public Transform GetTransform()
    {
        return cachedTransform;
    }

    public int GetAttackPowerWithBuffs()
    {
        if (StatusUtil.ContainStatusAndItsEffectIsActive(StatusType.Strong, ref towerStatus))
        {
            return AttackPower + Mathf.CeilToInt(AttackPower * 0.25f);
        }
        else if (StatusUtil.ContainStatusAndItsEffectIsActive(StatusType.Weak, ref towerStatus))
        {
            return AttackPower - Mathf.CeilToInt(AttackPower * 0.25f);
        }

        return AttackPower;
    }

    public float GetAttackSpeedWitBuff()
    {
        if (StatusUtil.ContainStatusAndItsEffectIsActive(StatusType.Haste, ref towerStatus))
        {
            return AttackSpeed + (AttackSpeed * 0.25f);
        }
        else if (StatusUtil.ContainStatusAndItsEffectIsActive(StatusType.Slow, ref towerStatus))
        {
            return AttackSpeed - (AttackSpeed * 0.25f);
        }

        return AttackSpeed;
    }

    public float GetMoveSpeedWithBuff()
    {
        if (StatusUtil.ContainStatusAndItsEffectIsActive(StatusType.Haste, ref towerStatus))
        {
            return MoveSpeed + (MoveSpeed * 0.25f);
        }
        else if (StatusUtil.ContainStatusAndItsEffectIsActive(StatusType.Slow, ref towerStatus))
        {
            return MoveSpeed - (MoveSpeed * 0.25f);
        }

        return MoveSpeed;
    }

    public bool HaveStatusEffect(StatusType type)
    {
        return StatusUtil.ContainStatusAndItsEffectIsActive(StatusType.Slow, ref towerStatus);
    }
}
