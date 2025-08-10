using System;
using System.Collections.Generic;

#nullable enable

namespace top.kuriko.Common
{
    record ComparerWrapper<T> : IComparer<T>
    {
        public Func<T, T, int> Compare { get; set; }
        public ComparerWrapper(Func<T, T, int> comparer) => Compare = comparer;
        int IComparer<T>.Compare(T x, T y) => Compare(x, y);
    }
}

#nullable restore
