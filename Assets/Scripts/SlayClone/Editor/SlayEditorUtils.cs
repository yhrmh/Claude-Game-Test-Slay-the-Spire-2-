#if UNITY_EDITOR
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace SlayClone.Editor
{
    // 所有 Editor 构建脚本共用的 TMP 字体加载工具
    public static class SlayEditorUtils
    {
        private const string FontName = "SourceHanSansCN-Regular SDF";
        private static TMP_FontAsset _cached;

        public static TMP_FontAsset LoadFont()
        {
            if (_cached != null) return _cached;

            var guids = AssetDatabase.FindAssets($"{FontName} t:TMP_FontAsset");
            if (guids.Length > 0)
            {
                _cached = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                    AssetDatabase.GUIDToAssetPath(guids[0]));
                return _cached;
            }

            Debug.LogWarning($"[SlayClone] 未找到字体 {FontName}，TMP 将使用默认字体");
            return null;
        }

        // 给 TMP 组件赋字体（找不到字体时静默跳过，不崩溃）
        public static void ApplyFont(TMP_Text tmp)
        {
            var font = LoadFont();
            if (font != null) tmp.font = font;
        }

        [MenuItem("SlayClone/清除存档（调试用）")]
        public static void DeleteSaveFile()
        {
            string path = Path.Combine(Application.persistentDataPath, "save.json");
            if (File.Exists(path))
            {
                File.Delete(path);
                Debug.Log($"[SlayClone] 存档已删除: {path}");
            }
            else
            {
                Debug.Log("[SlayClone] 没有找到存档文件，无需清除");
            }
        }
    }
}
#endif
