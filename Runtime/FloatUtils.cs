using System;
using System.Collections.Generic;
using System.Linq;

namespace top.kuriko.Common
{
    public static class FloatUtils
    {
        public static bool ApproximateEquals(this float a, float b, int digits = 5)
        => Math.Abs(MathF.Round(a, digits) - MathF.Round(b, digits)) < (1 / Math.Pow(10, digits));

        public static bool ApproximateEquals(this double a, double b, int digits = 5)
        => Math.Abs(Math.Round(a, digits) - Math.Round(b, digits)) < (1 / Math.Pow(10, digits));
    }
}
