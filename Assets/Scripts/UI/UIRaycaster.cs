using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIRaycaster : MonoBehaviour
{

    public static UIRaycaster Instance { private set; get; }

    public GraphicRaycaster GraphicRayCaster;
    public EventSystem EventSystem;

    private PointerEventData pointEventData;
    private List<RaycastResult> results = new List<RaycastResult>();


    private void Awake()
    {
        Instance = this;
        pointEventData = new PointerEventData(EventSystem);
    }

    public TowerSlot TryGetCard()
    {
        pointEventData.position = Input.mousePosition;

        results.Clear();

        GraphicRayCaster.Raycast(pointEventData, results);

        for (int i = 0; i < results.Count; i++)
        {
            var obj = results[i];

            if (obj.gameObject != null)
            {
                var card = obj.gameObject.GetComponent<TowerSlot>();

                if (card != null)
                    return card;
            }
        }

        return null;
    }
}
