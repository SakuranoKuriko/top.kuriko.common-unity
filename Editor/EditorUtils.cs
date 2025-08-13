using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UObj = UnityEngine.Object;

namespace top.kuriko.Unity.Common.Editor
{
    public static class EditorUtils
    {
        public static Vector2 CalcSize(this GUIContent content, GUIStyle style) => style.CalcSize(content);

        public static Vector2 CalcSize(this GUIStyle style, string str)
        => style.CalcSize(new GUIContent(str));
        
        public static IEnumerable<Vector2> CalcSizes(this GUIStyle style, params string[] strs)
        => CalcSizes(style, strs.AsEnumerable());
        
        public static IEnumerable<Vector2> CalcSizes(this GUIStyle style, IEnumerable<string> strs)
        => strs.Select(s => new GUIContent(s).CalcSize(style));

        public static (bool changed, T value) GUIChangeCheckField<T>(Func<T> action)
        {
            using var check = new EditorGUI.ChangeCheckScope();
            var v = action();
            return (check.changed, v);
        }
    }
}
