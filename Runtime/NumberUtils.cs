using System;

namespace top.kuriko.Common
{
    public static class NumberUtils
    {
        public static int LimitToRange(this int v, int min, int max) => Math.Max(Math.Min(max, v), min);
        public static uint LimitToRange(this uint v, uint min, uint max) => Math.Max(Math.Min(max, v), min);
        public static long LimitToRange(this long v, long min, long max) => Math.Max(Math.Min(max, v), min);
        public static ulong LimitToRange(this ulong v, ulong min, ulong max) => Math.Max(Math.Min(max, v), min);
        public static float LimitToRange(this float v, float min, float max) => MathF.Max(MathF.Min(max, v), min);
        public static double LimitToRange(this double v, double min, double max) => Math.Max(Math.Min(max, v), min);
    }
}
