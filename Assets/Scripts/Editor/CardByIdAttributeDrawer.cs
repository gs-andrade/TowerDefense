using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


[CustomPropertyDrawer(typeof(CardByIdAttribute))]
public class CardByIdAttributeDrawer : PropertyDrawer
{
    private bool isInitialized;
    private string[] cardOptions;
    private Dictionary<int, int> indexToId;
    private Dictionary<int, int> idToIndex;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (!isInitialized || cardOptions == null)
        {
            var allCollections = Resources.FindObjectsOfTypeAll(typeof(TowerCollection)) as TowerCollection[];

            if (allCollections == null || allCollections.Length <= 0)
            {
                Debug.LogError("Card Collection not found");
                return;

            }

            var collection = allCollections[0];

            indexToId = new Dictionary<int, int>();
            idToIndex = new Dictionary<int, int>();
            isInitialized = true;

            var cardOptions = new List<BaseData>(collection.DataList);

          //  var warriorsPassives = (Alias.SkillCollection.WarriorPassiveSkills).OrderBy(x => x.name).ToList();

            var skillOptions = new List<string>();
            skillOptions.Add("UNDEFINED");

            var index = 1;

            for (var i = 0; i < cardOptions.Count; i++)
            {
                var card = cardOptions[i];
                skillOptions.Add( $"{card.Alliance}/{card.Faction}/{card.Name}");
                indexToId[index] = card.id;
                idToIndex[card.id] = index;
                index++;
            }

            this.cardOptions = skillOptions.ToArray();
        }

        var currentId = property.intValue;
        int currentIndex;
        if (!idToIndex.TryGetValue(currentId, out currentIndex))
            currentIndex = 0;

        var newIndex = EditorGUI.Popup(position, currentIndex, cardOptions);
        int newId;
        if (!indexToId.TryGetValue(newIndex, out newId))
            newId = 0;

        if (currentId != newId)
            property.intValue = newId;
    }

}
