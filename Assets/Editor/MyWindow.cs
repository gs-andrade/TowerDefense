using UnityEngine;
using UnityEditor;
using System.Collections;
using System.Collections.Generic;

class MyWindow : EditorWindow
{

    private Alliance Alliance;
    private CardType CardType;

    private string Name;
    private string Description;
    private Sprite Sprite;
    private Color Color;

    private List<CardTag> Tags;
    private int Cost;
    private Faction Faction;


    [MenuItem("CardTd/My Window")]
    public static void ShowWindow()
    {
        // Get existing open window or if none, make a new one:
        MyWindow window = (MyWindow)GetWindow(typeof(MyWindow));
        window.Show();
    }

    void OnGUI()
    {

        GUILayout.Label("Card Type Settings", EditorStyles.boldLabel);

        Alliance = (Alliance)EditorGUILayout.EnumPopup("Alliance", Alliance);

        if (Alliance != Alliance.Player)
            CardType = CardType.Unit;
        else
        {
            CardType = (CardType)EditorGUILayout.EnumPopup("CardType", CardType);
        }

    }

    private void CreateTower(Alliance alliance)
    {
        TowerCollection myTarget = Resources.Load<TowerCollection>("ScriptableObject/Collection");

        TowerData asset = ScriptableObject.CreateInstance<TowerData>();

        var path = "Assets/ScriptableObject/Towers/NewTowerData.asset";

        if (alliance == Alliance.Enemy)
            path = "Assets/ScriptableObject/Enemy/NewTowerData.asset";

        asset.CardType = CardType.Unit;
        asset.Alliance = alliance;

        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();

        EditorUtility.FocusProjectWindow();

        // myTarget.UpdateReferences();

        Selection.activeObject = asset;
    }
}
