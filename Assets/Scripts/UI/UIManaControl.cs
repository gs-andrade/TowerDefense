using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManaControl : MonoBehaviour
{
    public static UIManaControl Instance;
    [Header("Mana")]
    public Text ManaAmmount;
    public Image ManaBarTotal;
    public float ManaRechargeRate;
    public float ManaMax = 10;
    private float manaCurrent;


    private void Awake()
    {
        if (Instance == null)
            Instance = this;

        if (Instance != this)
            Destroy(this);

        
    }

    public void RestartBattle()
    {
        IncreaseMana(ManaMax / 2);
    }
    public void IncreaseMana(float ammount)
    {
        manaCurrent += ammount;
    }

    public void DescreaseMana(float ammount)
    {
        manaCurrent -= ammount;
    }

    public bool CanMakeNextPlay(float cost)
    {
        return manaCurrent >= cost;
    }

    public float GetCurrentMana()
    {
        return manaCurrent;
    }

    public void UpdateMana()
    {

        if (manaCurrent >= ManaMax)
        {
            manaCurrent = ManaMax;
            return;
        }

        manaCurrent += Time.deltaTime * ManaRechargeRate;
        ManaAmmount.text = manaCurrent.ToString("0");
        ManaBarTotal.fillAmount = manaCurrent / ManaMax;
    }

}
