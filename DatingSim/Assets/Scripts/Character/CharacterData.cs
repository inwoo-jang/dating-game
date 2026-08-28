using System;
using UnityEngine;

namespace DatingSim.Character
{
    [Serializable]
    public class ExpressionSprite
    {
        public string key = "neutral";
        public Sprite sprite;
    }

    /// <summary>캐릭터 1명의 정적 데이터. Project 창 우클릭 → Create → DatingSim → Character Data 로 생성한다.</summary>
    [CreateAssetMenu(fileName = "Male01", menuName = "DatingSim/Character Data")]
    public class CharacterData : ScriptableObject
    {
        [Header("Identity")]
        public string id = "male01";
        public string displayName = "민준";
        [TextArea(2, 4)] public string tagline = "강아지상 / 표현이 빠른 타입";

        [Header("Visual")]
        public Color themeColor = new Color(1f, 0.62f, 0.62f);
        public ExpressionSprite[] expressions = new ExpressionSprite[0];

        public Sprite GetExpression(string key)
        {
            if (expressions == null || expressions.Length == 0) return null;
            if (!string.IsNullOrEmpty(key))
            {
                foreach (var e in expressions)
                    if (e != null && e.key == key) return e.sprite;
            }
            return expressions[0] != null ? expressions[0].sprite : null;
        }
    }
}
