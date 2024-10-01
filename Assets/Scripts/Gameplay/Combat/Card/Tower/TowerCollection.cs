using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "TowerCollection", menuName = "Custom/Collection/TowerCollection")]
public class TowerCollection : ScriptableObject
{
    public TowerData[] DataList;

    private Dictionary<int, TowerData> dictTower;
    public void Setup()
    {
        dictTower = new Dictionary<int, TowerData>();

        for (int i = 0; i < DataList.Length; i++)
        {
            var data = DataList[i];
            dictTower.Add(data.id, data);
        }
    }
    public BaseData GetCardById(int id)
    {
#if UNITY_EDITOR
        if (!dictTower.ContainsKey(id))
        {
            Debug.LogError("Skill not found. ID:" + id);
            return null;
        }
#endif

        return dictTower[id];
    }

#if UNITY_EDITOR

    private void OnValidate()
    {
        UpdateReferences();
    }
    private void UpdateReferences()
    {
        ResizeAndAddValueToArray(ref DataList, Resources.FindObjectsOfTypeAll(typeof(TowerData)) as TowerData[]);

        void ResizeAndAddValueToArray<T>(ref T[] array, T[] newObjs)
        {
            array = null;
            int lastd = -1;

            for(int i = 0; i < newObjs.Length; i++)
            {
                var data = newObjs[i] as TowerData;
                if (data.id > lastd)
                    lastd = data.id;
            }

            lastd++;

            Array.Resize(ref array, newObjs.Length);
            for (int i = 0; i < newObjs.Length; i++)
            {
                var data = newObjs[i] as TowerData;

                if (data.id == -1)
                {
                    data.id = lastd;
                    lastd++;
                }

                array[i] = newObjs[i];
            }
        }

        EditorUtility.SetDirty(this);
    }

#endif


#if UNITY_EDITOR
    [CustomEditor(typeof(TowerCollection))]
    public class TowerollectionEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            TowerCollection myTarget = (TowerCollection)target;

            if (GUILayout.Button("Create new tower"))
            {
                CreateTower(Alliance.Player);
            }

            if (GUILayout.Button("Update References"))
            {
                myTarget.UpdateReferences();
            }


        }

        private void CreateSpell()
        {
            TowerCollection myTarget = (TowerCollection)target;

            SpellData asset = ScriptableObject.CreateInstance<SpellData>();

            var path = "Assets/ScriptableObject/Spells/NewTowerData.asset";

            asset.CardType = CardType.Spell;
            asset.Alliance = Alliance.Player;

            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();

            EditorUtility.FocusProjectWindow();

            myTarget.UpdateReferences();

            Selection.activeObject = asset;
        }
        private void CreateTower(Alliance alliance)
        {
            TowerCollection myTarget = (TowerCollection)target;

            TowerData asset = ScriptableObject.CreateInstance<TowerData>();

            var path = "Assets/ScriptableObject/Towers/NewTowerData.asset";
           
            if(alliance == Alliance.Enemy)
                 path = "Assets/ScriptableObject/Enemy/NewTowerData.asset";

            asset.CardType = CardType.Unit;
            asset.Alliance = alliance;

            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();

            EditorUtility.FocusProjectWindow();

            myTarget.UpdateReferences();

            Selection.activeObject = asset;
        }
    }
#endif
}
