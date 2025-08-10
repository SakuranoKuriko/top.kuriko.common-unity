using UObj = UnityEngine.Object;

namespace top.kuriko.Unity.Common
{
    public static class Utils
    {
        public static bool IsNull(this UObj obj) => obj == null;
        public static bool IsNotNull(this UObj obj) => obj != null;
        public static bool IsNull(this object obj) => obj == null;
        public static bool IsNotNull(this object obj) => obj != null;
    }
}
