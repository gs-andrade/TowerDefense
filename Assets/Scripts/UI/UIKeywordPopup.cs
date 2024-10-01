using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIKeywordPopup : MonoBehaviour
{
    public TextMeshProUGUI TitleText;
    public TextMeshProUGUI DescriptionText;
    public Vector3 Offset;

    private Vector3 startPostion = Vector3.zero;
    private Transform tf;
    private float delayToHide;

    private void Awake()
    {
        if (tf == null)
            tf = transform;

        if (startPostion == Vector3.zero)
            startPostion = tf.position;
    }
    public void ShowPopup(string title, string description, Vector3 wordPosition)
    {
        TitleText.text = title;
        DescriptionText.text = description;

        tf.position = wordPosition + Offset;

        delayToHide = 0.25f;

        enabled = true;
    }

    private void FixedUpdate()
    {
        if (delayToHide > 0)
            delayToHide -= Time.deltaTime;
        else
            HidePopup();
    }

    public void HidePopup()
    {
        tf.position = startPostion;
        enabled = false;
    }
}
