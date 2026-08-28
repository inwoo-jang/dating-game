using System.Collections.Generic;
using System.IO;
using DatingSim.Character;
using UnityEditor;
using UnityEngine;

namespace DatingSim.EditorTools
{
    /// <summary>
    /// 메뉴: Tools ▸ DatingSim ▸ Import Character Sprites
    ///
    /// Assets/Art/Characters/MaleXX/ 안의 파일을 이름 규칙으로 읽어
    /// Sprite로 임포트하고 CharacterData의 표정 슬롯에 자동으로 꽂아준다.
    ///
    /// 파일 이름 규칙:  {characterId}_{expression}.png
    ///   예) male01_neutral.png / male01_smile.png / male01_serious.png
    /// </summary>
    public static class CharacterSpriteImporter
    {
        const string CharacterAssetPath = "Assets/Data/Characters";
        const string ArtRoot = "Assets/Art/Characters";

        [MenuItem("Tools/DatingSim/Import Character Sprites")]
        public static void Import()
        {
            var guids = AssetDatabase.FindAssets("t:CharacterData", new[] { CharacterAssetPath });
            if (guids.Length == 0)
            {
                Debug.LogWarning("[DatingSim] CharacterData 애셋이 없습니다. 먼저 Build Project Skeleton을 실행하세요.");
                return;
            }

            int assigned = 0;
            foreach (var guid in guids)
            {
                var data = AssetDatabase.LoadAssetAtPath<CharacterData>(AssetDatabase.GUIDToAssetPath(guid));
                if (data == null) continue;

                var found = new Dictionary<string, Sprite>();
                foreach (var texGuid in AssetDatabase.FindAssets("t:Texture2D", new[] { ArtRoot }))
                {
                    string path = AssetDatabase.GUIDToAssetPath(texGuid);
                    string file = Path.GetFileNameWithoutExtension(path);
                    if (!file.StartsWith(data.id + "_")) continue;

                    EnsureSprite(path);
                    var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                    if (sprite != null) found[file.Substring(data.id.Length + 1)] = sprite;
                }

                if (found.Count == 0)
                {
                    Debug.LogWarning($"[DatingSim] {data.id}: {ArtRoot} 아래에서 '{data.id}_*.png' 를 찾지 못했습니다.");
                    continue;
                }

                // 기존 슬롯 채우기 + 새 표정 추가
                var slots = new List<ExpressionSprite>(data.expressions ?? new ExpressionSprite[0]);
                foreach (var pair in found)
                {
                    var slot = slots.Find(s => s != null && s.key == pair.Key);
                    if (slot == null) slots.Add(new ExpressionSprite { key = pair.Key, sprite = pair.Value });
                    else slot.sprite = pair.Value;
                    assigned++;
                }

                // 비어 있는 슬롯은 아무 스프라이트로라도 채워 화면이 비지 않게 한다.
                Sprite fallback = null;
                foreach (var s in slots) if (s.sprite != null) { fallback = s.sprite; break; }
                foreach (var s in slots) if (s.sprite == null) s.sprite = fallback;

                data.expressions = slots.ToArray();
                EditorUtility.SetDirty(data);
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[DatingSim] 표정 스프라이트 {assigned}개 연결 완료.");
        }

        /// <summary>
        /// 텍스처를 Sprite(2D and UI)로 임포트하고 압축을 걸어준다.
        /// 1024×1536 PNG 한 장은 원본이 2MB라도 Crunch 압축 후 빌드에는 수백 KB로 들어간다.
        /// </summary>
        static void EnsureSprite(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return;

            bool changed = false;
            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                changed = true;
            }
            if (importer.mipmapEnabled) { importer.mipmapEnabled = false; changed = true; }
            if (!importer.alphaIsTransparency) { importer.alphaIsTransparency = true; changed = true; }
            if (importer.maxTextureSize != 1536) { importer.maxTextureSize = 1536; changed = true; }
            if (importer.textureCompression != TextureImporterCompression.Compressed)
            {
                importer.textureCompression = TextureImporterCompression.Compressed;
                changed = true;
            }
            if (!importer.crunchedCompression)
            {
                importer.crunchedCompression = true;
                importer.compressionQuality = 60;
                changed = true;
            }

            if (changed) importer.SaveAndReimport();
        }
    }
}
