using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(SubclassSelectorAttribute))]
public class SubclassSelectorDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (property.propertyType != SerializedPropertyType.ManagedReference)
        {
            EditorGUI.LabelField(position, label.text, "[SubclassSelector] needs [SerializeReference]");
            return;
        }

        EditorGUI.BeginProperty(position, label, property);

        float lineHeight = EditorGUIUtility.singleLineHeight;
        float spacing = EditorGUIUtility.standardVerticalSpacing;
        Rect labelRect = new Rect(position.x, position.y, EditorGUIUtility.labelWidth, lineHeight);
        Rect buttonRect = new Rect(position.x + EditorGUIUtility.labelWidth + 2, position.y,
                                   position.width - EditorGUIUtility.labelWidth - 2, lineHeight);

        object value = property.managedReferenceValue;

        if (value != null)
            property.isExpanded = EditorGUI.Foldout(labelRect, property.isExpanded, label, true);
        else
            EditorGUI.LabelField(labelRect, label);

        string typeName = value == null ? "None" : ObjectNames.NicifyVariableName(value.GetType().Name);
        if (EditorGUI.DropdownButton(buttonRect, new GUIContent(typeName), FocusType.Keyboard))
            ShowTypeMenu(property);

        if (value != null && property.isExpanded)
        {
            EditorGUI.indentLevel++;
            float y = position.y + lineHeight + spacing;
            foreach (SerializedProperty child in Children(property))
            {
                float h = EditorGUI.GetPropertyHeight(child, true);
                EditorGUI.PropertyField(new Rect(position.x, y, position.width, h), child, true);
                y += h + spacing;
            }
            EditorGUI.indentLevel--;
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float height = EditorGUIUtility.singleLineHeight;
        if (property.propertyType != SerializedPropertyType.ManagedReference
            || property.managedReferenceValue == null
            || !property.isExpanded)
            return height;

        foreach (SerializedProperty child in Children(property))
            height += EditorGUI.GetPropertyHeight(child, true) + EditorGUIUtility.standardVerticalSpacing;
        return height;
    }

    void ShowTypeMenu(SerializedProperty property)
    {
        Type baseType = GetBaseType();
        Type currentType = property.managedReferenceValue?.GetType();
        SerializedObject so = property.serializedObject;
        string path = property.propertyPath;

        var menu = new GenericMenu();
        menu.AddItem(new GUIContent("None"), currentType == null, () => SetValue(so, path, null));

        IEnumerable<Type> types = TypeCache.GetTypesDerivedFrom(baseType)
            .Append(baseType)
            .Where(t => !t.IsAbstract && !t.IsGenericType
                        && !typeof(UnityEngine.Object).IsAssignableFrom(t)
                        && t.GetConstructor(Type.EmptyTypes) != null)
            .Distinct()
            .OrderBy(t => t.Name);

        foreach (Type type in types)
        {
            Type captured = type;
            menu.AddItem(new GUIContent(ObjectNames.NicifyVariableName(type.Name)), type == currentType,
                () => SetValue(so, path, captured));
        }

        menu.ShowAsContext();
    }

    static void SetValue(SerializedObject so, string path, Type type)
    {
        so.Update();
        SerializedProperty property = so.FindProperty(path);
        object oldValue = property.managedReferenceValue;
        object newValue = type == null ? null : Activator.CreateInstance(type);

        // Keep shared fields (e.g. the sprite) when switching between face types.
        if (oldValue != null && newValue != null)
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(oldValue), newValue);

        property.managedReferenceValue = newValue;
        property.isExpanded = true;
        so.ApplyModifiedProperties();
    }

    Type GetBaseType()
    {
        Type t = fieldInfo.FieldType;
        if (t.IsArray) return t.GetElementType();
        if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>)) return t.GetGenericArguments()[0];
        return t;
    }

    static IEnumerable<SerializedProperty> Children(SerializedProperty property)
    {
        SerializedProperty it = property.Copy();
        SerializedProperty end = property.GetEndProperty();
        if (!it.NextVisible(true)) yield break;
        while (!SerializedProperty.EqualContents(it, end))
        {
            yield return it.Copy();
            if (!it.NextVisible(false)) break;
        }
    }
}
