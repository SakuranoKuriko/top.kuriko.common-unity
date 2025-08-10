#if UNITY_EDITOR
using System.IO;
using top.kuriko.Common;
using UnityEditor;
using UnityEngine;
using UObj = UnityEngine.Object;

namespace top.kuriko.Unity.Common.Editor
{
    public static class AssetUtils
    {
        public static void CreateAsset(UObj obj, string path)
        {
            if (!File.Exists(path))
            {
                AssetDatabase.CreateAsset(obj, path);
                return;
            }

            var fname = Path.GetFileName(path);
            var tmpdir = Path.Combine(path[..^fname.Length], "__generate_tmp");
            Directory.CreateDirectory(tmpdir);
            var tmpfn = Path.Combine(tmpdir, fname);
            AssetDatabase.CreateAsset(obj, tmpfn);
            FileUtil.ReplaceFile(tmpfn, path);
            AssetDatabase.DeleteAsset(tmpdir);
            AssetDatabase.ImportAsset(path);
        }
    }
}
#endif
