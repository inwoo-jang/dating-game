using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace DatingSim.EditorTools
{
    /// <summary>
    /// 메뉴: Tools ▸ DatingSim ▸ Create Korean Font Asset
    ///
    /// Assets/Art/Fonts 의 ttf로 TMP 폰트 애셋을 만든다.
    /// 한글은 글자 수가 많아서 아틀라스를 미리 굽지 않고 Dynamic 모드로 만든다.
    /// (필요한 글자만 실행 중에 아틀라스에 채워 넣으므로 빌드 용량이 작다.)
    /// </summary>
    public static class FontSetup
    {
        public const string FontAssetPath = "Assets/Art/Fonts/KoreanFont SDF.asset";
        const string FontDir = "Assets/Art/Fonts";

        [MenuItem("Tools/DatingSim/Create Korean Font Asset")]
        public static TMP_FontAsset CreateOrLoad()
        {
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
            if (existing != null) return existing;

            var source = FindSourceFont();
            if (source == null)
            {
                Debug.LogError($"[DatingSim] {FontDir} 에 한글 ttf가 없습니다.");
                return null;
            }

            var fontAsset = TMP_FontAsset.CreateFontAsset(
                source,
                samplingPointSize: 90,
                atlasPadding: 9,
                renderMode: GlyphRenderMode.SDFAA,
                atlasWidth: 1024,
                atlasHeight: 1024,
                atlasPopulationMode: AtlasPopulationMode.Dynamic,
                enableMultiAtlasSupport: true);

            fontAsset.name = Path.GetFileNameWithoutExtension(FontAssetPath);
            AssetDatabase.CreateAsset(fontAsset, FontAssetPath);

            // 머티리얼과 아틀라스 텍스처를 폰트 애셋의 하위 애셋으로 묶는다.
            if (fontAsset.material != null)
            {
                fontAsset.material.name = fontAsset.name + " Material";
                AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
            }
            if (fontAsset.atlasTextures != null && fontAsset.atlasTextures.Length > 0)
            {
                fontAsset.atlasTextures[0].name = fontAsset.name + " Atlas";
                AssetDatabase.AddObjectToAsset(fontAsset.atlasTextures[0], fontAsset);
            }

            EditorUtility.SetDirty(fontAsset);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(FontAssetPath);

            ApplyAsTmpDefault(fontAsset);
            Debug.Log($"[DatingSim] 한글 폰트 애셋 생성: {FontAssetPath} (source: {source.name})");
            return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
        }

        static Font FindSourceFont()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Font", new[] { FontDir }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var font = AssetDatabase.LoadAssetAtPath<Font>(path);
                if (font != null) return font;
            }
            return null;
        }

        /// <summary>TMP Settings의 기본 폰트를 바꿔서, 새로 만드는 텍스트도 자동으로 한글이 나오게 한다.</summary>
        static void ApplyAsTmpDefault(TMP_FontAsset fontAsset)
        {
            var settings = TMP_Settings.instance;
            if (settings == null) return;

            var so = new SerializedObject(settings);
            var prop = so.FindProperty("m_defaultFontAsset");
            if (prop == null) return;

            prop.objectReferenceValue = fontAsset;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
        }
    }
}
