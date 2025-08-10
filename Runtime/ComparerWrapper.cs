using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
