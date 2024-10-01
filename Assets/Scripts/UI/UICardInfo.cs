using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICardInfo : MonoBehaviour
{
    [Header("Card")]
    public Image CardImage;
    public TextMeshProUGUI CardName;
    public TextMeshProUGUI CardDescription;

    [Header("Lock")]
    public Image LockImage;
    public Sprite LockedSprite;
    public Sprite UnlockedSprite;

    private UICardStatsInfo[] statsInfo;
    private ICard lastICard;
    private TowerInstance lastTowerInstance;

    private bool lockInfo;


    private void Awake()
    {
        statsInfo = GetComponentsInChildren<UICardStatsInfo>(true);
        ResetCardInfo();
        SetLockState(false);
    }

    private void Update()
    {
        var state = PlayerTowerController.Instance.GetPlayerState();

        switch (state)
        {
            case StatePlayerType.AwaitInput:
                {
                    LockInfo();

                    if (lockInfo && !lastTowerInstance)
                    {
                        ShowTowerInstance(lastTowerInstance);
                        return;
                    }

                    if (!TryGetCardData() && !TryGetTowerInstance())
                        ResetCardInfo();

                    break;
                }

            default:
                SetLockState(false);
                break;
        }
    }

    private void LockInfo()
    {
        if (Input.GetMouseButtonDown(1))
        {
            if ((lastICard != null || lastTowerInstance != null) && !lockInfo)
                SetLockState(true);
            else
                SetLockState(false);
        }
        else if (lockInfo && Input.GetMouseButtonDown(0))
            SetLockState(false);
    }

    private void SetLockState(bool state)
    {
        lockInfo = state;

        if (state)
            LockImage.sprite = LockedSprite;
        else
            LockImage.sprite = UnlockedSprite;
    }

    private void ResetCardInfo()
    {
        for (int i = 0; i < statsInfo.Length; i++)
        {
            var info = statsInfo[i];
            info.SetStat(-1);
        }

        CardImage.sprite = null;
        CardName.text = string.Empty;
        CardDescription.text = string.Empty;
        lastICard = null;
        lastTowerInstance = null;
        SetLockState(false);
    }

    private void ShowGenericCardInfo(string name, string description, Sprite sprite)
    {
        CardImage.sprite = sprite;
        CardName.text = name;
        CardDescription.text = description;
    }

    private bool TryGetTowerInstance()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero, 1, Grid.Instance.PlayerLayer);

        if (!hit)
            hit = Physics2D.Raycast(mousePosition, Vector2.zero, 1, Grid.Instance.EnemyLayer);

        if (hit)
        {
            var instance = hit.collider.GetComponent<TowerInstance>();

            if (instance == null)
                return false;

            lastTowerInstance = instance;

            ShowTowerInstance(instance);

            return true;
        }

        return false;
    }

    private void ShowTowerInstance(TowerInstance instance)
    {
        if (instance == null)
            return;

        if (!instance.IsAlive())
        {
            ResetCardInfo();
            return;
        }

        ShowGenericCardInfo(instance.Name, instance.Description, instance.Sprite);

        for (int i = 0; i < statsInfo.Length; i++)
        {
            var stats = statsInfo[i];

            float attribute = 0;
            Color textColor = Color.white;

            switch (stats.AttributeIndex)
            {
                case TowerAttributeIndex.Life:
                    {
                        attribute = instance.LifeCurrent;
                        break;
                    }

                case TowerAttributeIndex.Attack:
                    {
                        attribute = instance.GetAttackPowerWithBuffs();

                        if (instance.HaveStatusEffect(StatusType.Strong))
                            textColor = Color.green;
                        else if (instance.HaveStatusEffect(StatusType.Weak))
                            textColor = Color.red;

                        break;
                    }

                case TowerAttributeIndex.Speed:
                    {
                        attribute = instance.GetAttackSpeedWitBuff();

                        if (instance.HaveStatusEffect(StatusType.Haste))
                            textColor = Color.green;
                        else if (instance.HaveStatusEffect(StatusType.Slow))
                            textColor = Color.red;

                        break;
                    }

                case TowerAttributeIndex.Range:
                    {
                        attribute = instance.Reach;
                        break;
                    }

                case TowerAttributeIndex.Armor:
                    {
                        attribute = instance.Armor;
                        break;
                    }

                case TowerAttributeIndex.Movement:
                    {
                        attribute = instance.MoveSpeed;
                        break;
                    }
            }


            stats.SetColor(textColor);
            stats.SetStat(attribute);
        }
    }


    private bool TryGetCardData()
    {
        var cardInHand = UIRaycaster.Instance.TryGetCard();

        if (cardInHand != null)
        {
            var data = cardInHand.GetCardData();

            if (data != null)
            {
                if (data != lastICard)
                {
                    lastICard = data;
                    if (lastICard.GetCardType() == CardType.Unit)
                    {
                        var unit = lastICard as TowerData;
                        ShowTowerData(unit);
                    }
                    else if (lastICard.GetCardType() == CardType.Spell)
                    {
                        var spell = lastICard as SpellData;
                        ShowSpellData(spell);
                    }

                    lastTowerInstance = null;

                }
                return true;
            }
        }


        return false;
    }

    private void ShowSpellData(SpellData data)
    {
        ShowGenericCardInfo(data.Name, data.Description, data.Sprite);
    }
    private void ShowTowerData(TowerData data)
    {
        ShowGenericCardInfo(data.Name, data.Description, data.Sprite);

        for (int i = 0; i < statsInfo.Length; i++)
        {
            var stats = statsInfo[i];
            stats.SetStat(TowerUtil.GetTowerAttribute(ref data, stats.AttributeIndex));
        }

    }


}
