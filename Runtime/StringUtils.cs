using System.Diagnostics.CodeAnalysis;

#nullable enable

namespace top.kuriko.Common
{
    public static class StringUtils
    {
        public static bool IsNullOrEmpty([AllowNull] [NotNullWhen(false)] this string value) => string.IsNullOrEmpty(value);
        public static bool IsNullOrWhiteSpace([AllowNull] [NotNullWhen(false)] this string value) => string.IsNullOrWhiteSpace(value);
    }
}

#nullable restore
