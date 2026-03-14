#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace SlayClone.Editor
{
    /// <summary>
    /// 把 images/ 目录下所有 PNG 的 TextureType 改成 Sprite，
    /// 确保 Resources.Load / AssetDatabase.LoadAssetAtPath 能拿到 Sprite 对象。
    /// 菜单：SlayClone/批量设置图片为 Sprite 类型
    /// </summary>
    public static class TextureImportFixer
    {
        [MenuItem("SlayClone/批量设置图片为 Sprite 类型")]
        public static void FixTextureImportSettings()
        {
            var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Resources/images" });
            int fixed_count = 0;

            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var guid in guids)
                {
                    var path     = AssetDatabase.GUIDToAssetPath(guid);
                    var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                    if (importer == null) continue;

                    if (importer.textureType == TextureImporterType.Sprite) continue;

                    importer.textureType         = TextureImporterType.Sprite;
                    importer.spriteImportMode    = SpriteImportMode.Single;
                    importer.alphaIsTransparency = true;
                    importer.mipmapEnabled       = false;
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                    fixed_count++;
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }

            AssetDatabase.Refresh();
            Debug.Log($"[TextureImportFixer] 完成：共修复 {fixed_count} 张纹理的导入设置 → Sprite 类型");
        }
    }
}
#endif
