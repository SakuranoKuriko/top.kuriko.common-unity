#if UNITY_EDITOR
using UnityEditor;

namespace top.kuriko.Unity.Common.Editor
{
    public class EditorLayout
    {
        public static float Spacing = 5;
        public static float InlineHeight = EditorGUIUtility.singleLineHeight;
        public static float LineSpacing = EditorGUIUtility.standardVerticalSpacing;
        public static float LineHeight = InlineHeight + LineSpacing;
        public static float CheckBoxSize = InlineHeight - 4;
    }
}
#endif
