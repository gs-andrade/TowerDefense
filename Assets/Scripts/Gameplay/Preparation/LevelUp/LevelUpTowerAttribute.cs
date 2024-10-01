using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelUpAttribute", menuName = "Custom/LevelUp/TowerAttribute", order = 1)]
public class LevelUpTowerAttribute : LevelUpTowerBase
{
    public LevelUpAttributtesInfo[] LevelUpAttributtesInfo;
    public override void LevelUpTower(ref TowerData data)
    {
        TowerUtil.LevelUpTowerAttribute(ref data, ref LevelUpAttributtesInfo);
    }

#if UNITY_EDITOR
    private string lastScriptableObjectName;
    private void OnValidate()
    {
        if(LevelUpAttributtesInfo != null && LevelUpAttributtesInfo.Length > 0)
        {

            var info = LevelUpAttributtesInfo[0];

            string name = $"lvlTw - {info.TowerAttributeIndex}{info.Ammount}{info.SumType}";

            if (string.IsNullOrEmpty(lastScriptableObjectName))
                lastScriptableObjectName = name;

            if (lastScriptableObjectName != name)
            {
                lastScriptableObjectName = name;
                string assetPath = UnityEditor.AssetDatabase.GetAssetPath(this.GetInstanceID());
                UnityEditor.AssetDatabase.RenameAsset(assetPath, name);
            }
        }
    }

#endif
}

[System.Serializable]
public class LevelUpAttributtesInfo
{
    public TowerAttributeIndex TowerAttributeIndex;
    public float Ammount;
    public SumType SumType;
}

public enum SumType
{
    Flat,
    Percentage
}
