using Codice.Client.Common.GameUI;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem.iOS;

[CustomEditor(typeof(EntityStats))]
public class EntityStatsEditor : Editor
{
    SerializedProperty entityType;
    SerializedProperty maxHp;
    SerializedProperty hp;
    SerializedProperty baseSpeed;
    SerializedProperty speed;
    SerializedProperty maxEnergy;
    SerializedProperty currentEnergy;
    SerializedProperty baseDefense;
    SerializedProperty defense;
    SerializedProperty damage;
    SerializedProperty attackSpeed;
    SerializedProperty range;

    private void OnEnable()
    {
        entityType = serializedObject.FindProperty("<entityType>k__BackingField");
        maxHp = serializedObject.FindProperty("<maxHp>k__BackingField");
        hp = serializedObject.FindProperty("<Hp>k__BackingField");
        baseSpeed = serializedObject.FindProperty("<baseSpeed>k__BackingField");
        speed = serializedObject.FindProperty("<Speed>k__BackingField");
        maxEnergy = serializedObject.FindProperty("<MaxEnergy>k__BackingField");
        currentEnergy = serializedObject.FindProperty("<CurrentEnergy>k__BackingField");
        baseDefense = serializedObject.FindProperty("<baseDefense>k__BackingField");
        defense = serializedObject.FindProperty("<Defense>k__BackingField");
        damage = serializedObject.FindProperty("<Damage>k__BackingField");
        attackSpeed = serializedObject.FindProperty("<attackSpeed>k__BackingField");
        range = serializedObject.FindProperty("<range>k__BackingField");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(entityType);

        EditorGUILayout.Space();
        var style = new  GUIStyle(EditorStyles.boldLabel);
        style.normal.textColor = Color.green;
        EditorGUILayout.LabelField("Stats", style);
        EditorGUILayout.PropertyField(maxHp);
        EditorGUILayout.PropertyField(hp);

        if ((EntityType)entityType.enumValueIndex != EntityType.Turret)
        {
            EditorGUILayout.PropertyField(baseSpeed);
            EditorGUILayout.PropertyField(speed);
        }

        EditorGUILayout.PropertyField(baseDefense);
        EditorGUILayout.PropertyField(defense);
        EditorGUILayout.PropertyField(damage);
        EditorGUILayout.PropertyField(attackSpeed);
        EditorGUILayout.PropertyField(maxEnergy);
        EditorGUILayout.PropertyField(currentEnergy);
        EditorGUILayout.PropertyField(range);
  
    
    }

    
}

