using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using USProp = UnityEditor.SerializedProperty;
namespace top.kuriko.Unity.Common.Editor
{
    public static class SerializedPropertyUtils
    {
        static readonly Regex FindParentInArrayRegex = new(@"^data\[(\\d+)\]$", RegexOptions.Compiled);

        public static USProp FindParent(this USProp prop)
        {
            var propertyPaths = prop.propertyPath.Split('.');
            if (propertyPaths.Length <= 1)
            {
                return default;
            }

            var parent = prop.serializedObject.FindProperty(propertyPaths.First());
            for (var index = 1; index < propertyPaths.Length - 1; index++)
            {
                if (propertyPaths[index] == "Array" && propertyPaths.Length > index + 1 && Regex.IsMatch(propertyPaths[index + 1], "^data\\[\\d+\\]$"))
                {
                    var match = FindParentInArrayRegex.Match(propertyPaths[index + 1]);
                    var arrayIndex = int.Parse(match.Groups[1].Value);
                    parent = parent.GetArrayElementAtIndex(arrayIndex);
                    index++;
                }
                else
                {
                    parent = parent.FindPropertyRelative(propertyPaths[index]);
                }
            }

            return parent;
        }

        public static SerializedProperty<T> FindParent<T>(this USProp p)
        => p.FindParent().AsTyped<T>();

        public static SerializedProperty<T> AsTyped<T>(this USProp p) => new(p);

        public static SerializedProperty<T> FindProperty<T>(this USProp p, string path)
        => p.AsTyped<object>().FindProperty<T>(path);

        public static SerializedProperty<T> FindProperty<T>(this USProp p, params string[] paths)
        => paths.Length > 0 ? p.AsTyped<object>().FindProperty<T>(paths) : throw new System.ArgumentException();

        public static SerializedProperty<T> FindProperty<T>(this USProp p, IEnumerable<string> paths)
        => p.AsTyped<object>().FindProperty<T>(paths);
    }
}
