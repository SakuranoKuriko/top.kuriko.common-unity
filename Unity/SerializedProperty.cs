#if UNITY_EDITOR
using USProp = UnityEditor.SerializedProperty;
using UObj = UnityEngine.Object;
using System;
using UnityEngine;
using System.Reflection;
using UnityEditor;
using top.kuriko.Common;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace top.kuriko.Unity.Common.Editor
{
    public class SerializedProperty<T>
    {
        public USProp prop;

        private static readonly Type Type = typeof(T);
        private static readonly bool IsEnumFlag = Type.GetCustomAttribute<FlagsAttribute>() != null;
        private static readonly T[] EnumValues = Type.IsEnum ? (T[])Enum.GetValues(Type) : null;
        private static readonly Dictionary<T, int> EnumIndexes
        = EnumValues?.Select((v, i) => (v, i)).ToDictionary(v => v.v, v => v.i);

        public T Value
        {
            get
            {
                if (Type == typeof(int))
                    return (T)Convert.ChangeType(prop.intValue, Type);
                else if (Type == typeof(uint))
                    return (T)Convert.ChangeType(prop.uintValue, Type);
                else if (Type == typeof(float))
                    return (T)Convert.ChangeType(prop.floatValue, Type);
                else if (Type == typeof(double))
                    return (T)Convert.ChangeType(prop.doubleValue, Type);
                else if (Type == typeof(bool))
                    return (T)Convert.ChangeType(prop.boolValue, Type);
                else if (Type == typeof(long))
                    return (T)Convert.ChangeType(prop.longValue, Type);
                else if (Type == typeof(ulong))
                    return (T)Convert.ChangeType(prop.ulongValue, Type);
                else if (Type == typeof(string))
                    return (T)Convert.ChangeType(prop.stringValue, Type);
                else if (Type == typeof(Color))
                    return (T)Convert.ChangeType(prop.colorValue, Type);
                else if (typeof(AnimationCurve).IsAssignableFrom(Type))
                    return (T)Convert.ChangeType(prop.animationCurveValue, Type);
                else if (typeof(Gradient).IsAssignableFrom(Type))
                    return (T)Convert.ChangeType(prop.gradientValue, Type);
                else if (typeof(UObj).IsAssignableFrom(Type))
                    return (T)Convert.ChangeType(prop.objectReferenceValue, Type);
                else if (Type == typeof(Vector2))
                    return (T)Convert.ChangeType(prop.vector2Value, Type);
                else if (Type == typeof(Vector3))
                    return (T)Convert.ChangeType(prop.vector3Value, Type);
                else if (Type == typeof(Vector4))
                    return (T)Convert.ChangeType(prop.vector4Value, Type);
                else if (Type == typeof(Vector2Int))
                    return (T)Convert.ChangeType(prop.vector2IntValue, Type);
                else if (Type == typeof(Vector3Int))
                    return (T)Convert.ChangeType(prop.vector3IntValue, Type);
                else if (Type == typeof(Quaternion))
                    return (T)Convert.ChangeType(prop.quaternionValue, Type);
                else if (Type == typeof(Rect))
                    return (T)Convert.ChangeType(prop.rectValue, Type);
                else if (Type == typeof(RectInt))
                    return (T)Convert.ChangeType(prop.rectIntValue, Type);
                else if (Type == typeof(Bounds))
                    return (T)Convert.ChangeType(prop.boundsValue, Type);
                else if (Type == typeof(BoundsInt))
                    return (T)Convert.ChangeType(prop.boundsIntValue, Type);
                if (Type.IsEnum)
                {
                    if (IsEnumFlag)
                        return (T)Convert.ChangeType(prop.enumValueFlag, Type);
                    return EnumValues[prop.enumValueIndex];
                }
                return (T)prop.managedReferenceValue;
            }
            set
            {
                if (Type == typeof(int))
                    prop.intValue = (int)(object)value;
                else if (Type == typeof(uint))
                    prop.uintValue = (uint)(object)value;
                else if (Type == typeof(float))
                    prop.floatValue = (float)(object)value;
                else if (Type == typeof(double))
                    prop.doubleValue = (double)(object)value;
                else if (Type == typeof(bool))
                    prop.boolValue = (bool)(object)value;
                else if (Type == typeof(long))
                    prop.longValue = (long)(object)value;
                else if (Type == typeof(ulong))
                    prop.ulongValue = (ulong)(object)value;
                else if (Type == typeof(string))
                    prop.stringValue = (string)(object)value;
                else if (Type == typeof(Color))
                    prop.colorValue = (Color)(object)value;
                else if (typeof(AnimationCurve).IsAssignableFrom(Type))
                    prop.animationCurveValue = (AnimationCurve)(object)value;
                else if (typeof(Gradient).IsAssignableFrom(Type))
                    prop.gradientValue = (Gradient)(object)value;
                else if (typeof(UObj).IsAssignableFrom(Type))
                    prop.objectReferenceValue = (UObj)(object)value;
                else if (Type == typeof(Vector2))
                    prop.vector2Value = (Vector2)(object)value;
                else if (Type == typeof(Vector3))
                    prop.vector3Value = (Vector3)(object)value;
                else if (Type == typeof(Vector4))
                    prop.vector4Value = (Vector4)(object)value;
                else if (Type == typeof(Vector2Int))
                    prop.vector2IntValue = (Vector2Int)(object)value;
                else if (Type == typeof(Vector3Int))
                    prop.vector3IntValue = (Vector3Int)(object)value;
                else if (Type == typeof(Quaternion))
                    prop.quaternionValue = (Quaternion)(object)value;
                else if (Type == typeof(Rect))
                    prop.rectValue = (Rect)(object)value;
                else if (Type == typeof(RectInt))
                    prop.rectIntValue = (RectInt)(object)value;
                else if (Type == typeof(Bounds))
                    prop.boundsValue = (Bounds)(object)value;
                else if (Type == typeof(BoundsInt))
                    prop.boundsIntValue = (BoundsInt)(object)value;
                else if (Type.IsEnum)
                {
                    if (IsEnumFlag)
                        prop.enumValueFlag = (int)(object)value;
                    else prop.enumValueIndex = EnumIndexes[value];
                }
                else prop.managedReferenceValue = value;
            }
        }

        public SerializedObject serializedObject => prop.serializedObject;

        public SerializedProperty(USProp p) => prop = p;

        public SerializedProperty<TProp> FindProperty<TProp>(string path)
        {
            USProp p = prop;
            foreach(var step in path.Split(new[] { '/', '\\', '.' }, StringSplitOptions.RemoveEmptyEntries))
            {
                p = p.FindPropertyRelative(step);
                if (p == null)
                    return null;
            }
            return p;
        }
        
        public SerializedProperty<TProp> FindProperty<TProp>(params string[] paths)
        {
            USProp p = prop;
            foreach(var step in paths)
            {
                if (step.IsNullOrEmpty())
                    continue;
                p = p.FindPropertyRelative(step);
                if (p == null)
                    return null;
            }
            return p;
        }

        public SerializedProperty<TProp> FindProperty<TProp>(IEnumerable<string> paths)
        => FindProperty<TProp>(paths.ToArray());

        public static implicit operator USProp(SerializedProperty<T> p) => p.prop;
        public static implicit operator SerializedProperty<T>(USProp p) => new(p);

        public static implicit operator T(SerializedProperty<T> p) => p.Value;
    }
}
#endif
