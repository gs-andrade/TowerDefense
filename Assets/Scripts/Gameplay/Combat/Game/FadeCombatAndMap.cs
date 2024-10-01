using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FadeCombatAndMap : MonoBehaviour
{
    [SerializeField] private float fadeSpeed;
    [SerializeField] private CanvasGroup combatFather;
    [SerializeField] private CanvasGroup mapFather;
    [SerializeField] private EnemyTowerController etc;
    [SerializeField] private LevelController lc;
    //public GameObject grid;

    [SerializeField] private bool combatToMap;
    [SerializeField] private bool mapToCombat;
    [HideInInspector] public bool oncePerCombat;

    [SerializeField] private bool StartWithCombat;
    

    void Awake()
    {
        //grid.SetActive(false);
        if (!StartWithCombat)
        {
            combatFather.interactable = false;
            combatFather.blocksRaycasts = false;
            combatFather.alpha = 0;
            mapFather.interactable = true;
            mapFather.blocksRaycasts = true;
            mapFather.alpha = 1;
        }
        else
        {
            combatFather.interactable = true;
            combatFather.blocksRaycasts = true;
            combatFather.alpha = 1;
            mapFather.interactable = false;
            mapFather.blocksRaycasts = false;
            mapFather.alpha = 0;
        }
    }

    void Update()
    {
        if (combatToMap)
        {
            //Debug.Log(mapFather.alpha);
            //combatFather.alpha -= fadeSpeed * Time.deltaTime;
            //mapFather.alpha += fadeSpeed * Time.deltaTime;
            combatFather.alpha = 0;
            mapFather.alpha = 1;

            if (mapFather.alpha == 1)
            {
                combatToMap = false;
            }
        }

        if (mapToCombat)
        {
            var alphaForCombatFather = fadeSpeed * Time.deltaTime;
            Debug.Log(combatFather.alpha);
            combatFather.alpha = alphaForCombatFather;
            //mapFather.alpha -= fadeSpeed * Time.deltaTime;
            //Debug.Log(combatFather.alpha);
            //combatFather.alpha = 0f;
            mapFather.alpha = 0f;

            if(combatFather.alpha == 1)
            {
                lc.StateCombat();
                mapToCombat = false;
            }
        }
    }

    public void StartCombat(EnemyDeckData edd)
    {
        //etc.DebugLevelData = edd;
        combatFather.interactable = true;
        combatFather.blocksRaycasts = true;
        mapFather.interactable = false;
        mapFather.blocksRaycasts = false;
        mapToCombat = true;
    }

    public void StartMap()
    {
        combatFather.interactable = false;
        combatFather.blocksRaycasts = false;
        mapFather.interactable = true;
        mapFather.blocksRaycasts = true;
        combatToMap = true;
    }
}
