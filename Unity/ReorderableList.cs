#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static UnityEditorInternal.ReorderableList;
using UObj = UnityEngine.Object;
using URList = UnityEditorInternal.ReorderableList;

namespace top.kuriko.Unity.Common.Editor
{
    public class ReorderableList : ReorderableList<object>
    {
        public ReorderableList(SerializedProperty prop) : base(prop) { }

        public override SerializedProperty<object> GetArrayElementAtIndex(int index) => list.serializedProperty.GetArrayElementAtIndex(index);
        public SerializedProperty<T> GetArrayElementAtIndex<T>(int index) => list.serializedProperty.GetArrayElementAtIndex(index);
    }

    public class ReorderableList<T>
    {
        public static class Styles
        {
            public static GUIContent AddContent = EditorGUIUtility.TrIconContent("Toolbar Plus", "Add to the list");
            public static GUIStyle AddStyle = "RL FooterButton";
            public static GUIContent SubContent = EditorGUIUtility.TrIconContent("Toolbar Minus", "Remove selection from the list");
            public static GUIStyle SubStyle = AddStyle;
        }

        public URList list;

        public string Header;
        public ElementCallbackDelegate drawElementCallback;
        public ElementHeightCallbackDelegate elementHeightCallback
        {
            get => list.elementHeightCallback;
            set => list.elementHeightCallback = value;
        }
        public float elementHeight
        {
            get => list.elementHeight;
            set => list.elementHeight = value;
        }
        public ReorderCallbackDelegateWithDetails onReorderCallbackWithDetails;

        public RemoveCallbackDelegate onRemoveCallback;

        public int maxViewSize = int.MaxValue;

        public ReorderableList(SerializedProperty prop) => list = new(prop.serializedObject, prop, true, true, false, false)
        {
            drawHeaderCallback = rect =>
            {
                EditorGUI.LabelField(rect, $"{Header}: {prop.arraySize}", EditorStyles.boldLabel);
                if (GUI.Button(new(rect.width - (EditorGUI.indentLevel - prop.depth) * 15, rect.y, 20, 13), Styles.AddContent, Styles.AddStyle))
                {
                    prop.serializedObject.UpdateIfRequiredOrScript();
                    prop.InsertArrayElementAtIndex(prop.arraySize);
                    prop.serializedObject.ApplyModifiedProperties();
                }
            },
            drawElementCallback = (rect, index, isActive, isFocused) =>
            {
                if (index >= count)
                    return;
                drawElementCallback?.Invoke(new(rect.x + 5, rect.y, rect.width - 30, rect.height), index, isActive, isFocused);

                rect.xMin = rect.width + 16f - (EditorGUI.indentLevel - prop.depth) * 15f;
                rect.y += 2;
                rect.width = 20f;
                if (GUI.Button(rect, Styles.SubContent, Styles.SubStyle))
                {
                    prop.serializedObject.UpdateIfRequiredOrScript();
                    prop.DeleteArrayElementAtIndex(index);
                    prop.serializedObject.ApplyModifiedProperties();
                }
            },
            onReorderCallbackWithDetails = (list, oldIndex, newIndex) => onReorderCallbackWithDetails?.Invoke(list, oldIndex, newIndex),
            footerHeight = 0,
            drawFooterCallback = _ => { },
            onRemoveCallback = list => onRemoveCallback?.Invoke(list),
        };

        public int count => list.count;
        public float GetHeight() => list.GetHeight();
        public void DoList(Rect rect) => list.DoList(rect);
        public void DoLayoutList() => list.DoLayoutList();
        public virtual SerializedProperty<T> GetArrayElementAtIndex(int index) => list.serializedProperty.GetArrayElementAtIndex(index);
    }
}
#endif
