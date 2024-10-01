using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "LevelUpCollection", menuName = "Custom/Collection/LevelUpCollection")]
public class LevelUpCollection : ScriptableObject
{
    public LevelUpTowerBase[] LevelUpTowerList;



    public void GenerateRandomList(Rarity rarity, int currentLevel, ref List<LevelUpTowerBase> levelUpList)
    {
        levelUpList.Clear();

        for (int i = 0; i < LevelUpTowerList.Length; i++)
        {
            var levelInfo = LevelUpTowerList[i];

            if (currentLevel < levelInfo.MinimunLevel || currentLevel > levelInfo.MaximunLevel ||
                rarity != levelInfo.Rarity)
                continue;

            levelUpList.Add(levelInfo);
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        UpdateReferences();
    }

    public void UpdateReferences()
    {
        LevelUpTowerList = Resources.FindObjectsOfTypeAll(typeof(LevelUpTowerBase)) as LevelUpTowerBase[];
        EditorUtility.SetDirty(this);
    }
#endif
}

#if UNITY_EDITOR
[CustomEditor(typeof(LevelUpCollection))]
public class LevelUpCollectionEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        LevelUpCollection myTarget = (LevelUpCollection)target;

        if (GUILayout.Button("Update References"))
        {
            myTarget.UpdateReferences();
        }
    }
}

#endif