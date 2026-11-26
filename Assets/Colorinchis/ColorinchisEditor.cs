
using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;

[CustomEditor(typeof(Colorinchis))]
public class ColorinchisEditor : Editor
{
    private string[] colorNames;

    private void OnEnable()
    {
        var flags = BindingFlags.Public | BindingFlags.Static;

        var properties = typeof(Color)
            .GetProperties(flags)
            .Where(p => p.PropertyType == typeof(Color))
            .Select(p => p.Name);

        var campos = typeof(Color)
            .GetFields(flags)
            .Where(f => f.FieldType == typeof(Color))
            .Select(f => f.Name);

        colorNames = properties
            .Concat(campos)
            .Distinct()
            .OrderBy(n => n)
            .ToArray();
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        DrawPropertiesExcluding(
            serializedObject,
            "colorinchi"
        );

        SerializedProperty colorProperty =
            serializedObject.FindProperty("colorinchi");

        int index = Array.IndexOf(
            colorNames,
            colorProperty.stringValue
        );

        if (index < 0)
            index = 0;

        int nuevoIndice = EditorGUILayout.Popup(
            "Color",
            index,
            colorNames
        );

        colorProperty.stringValue = colorNames[nuevoIndice];

        serializedObject.ApplyModifiedProperties();
    }
}

