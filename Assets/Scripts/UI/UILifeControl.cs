using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UILifeControl : MonoBehaviour
{
    [Header("Mana")]
    public Text LifeAmmount;
    public Image ManaBarTotal;

    private float totalLife;
    
    public void Setup(float totalLife)
    {
        this.totalLife = totalLife;
        UpdateLife(totalLife);
    }

    public void UpdateLife(float currentLife)
    {
        LifeAmmount.text = $"{currentLife} / {totalLife}";
        ManaBarTotal.fillAmount = (float)currentLife / totalLife;
    }
}
