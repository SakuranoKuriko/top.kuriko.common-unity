#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UObj = UnityEngine.Object;

namespace top.kuriko.Unity.Common.Editor
{
    public static class EditorUtils
    {
        public static Vector2 CalcSize(this GUIContent content, GUIStyle style) => style.CalcSize(content);

        public static (bool changed, T value) GUIChangeCheckField<T>(Func<T> action)
        {
            using var check = new EditorGUI.ChangeCheckScope();
            var v = action();
            return (check.changed, v);
        }
    }
}
#endif
