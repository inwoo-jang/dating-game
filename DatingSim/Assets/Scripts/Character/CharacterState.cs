using System;
using UnityEngine;

namespace DatingSim.Character
{
    /// <summary>한 캐릭터와의 관계 상태. 세이브에 그대로 직렬화된다.</summary>
    [Serializable]
    public class CharacterState
    {
        public string id;
        public int affection;
        public int trust;
        /// <summary>끌림. 호감·신뢰와 달리 '분위기'로 오르내린다. 술자리·밤 데이트에서 크게 움직인다.</summary>
        public int attraction;
        public int lastInteractionDay = -1;
        public RelationshipStage stage = RelationshipStage.Stranger;

        public CharacterState() { }
        public CharacterState(string id) { this.id = id; }

        public void Apply(int affectionDelta, int trustDelta, int attractionDelta = 0)
        {
            affection = Mathf.Clamp(affection + affectionDelta, 0, 100);
            trust = Mathf.Clamp(trust + trustDelta, 0, 100);
            attraction = Mathf.Clamp(attraction + attractionDelta, 0, 100);
            RecalculateStage();
        }

        /// <summary>호감도/신뢰도 조합으로 단계를 승격한다. 한 번 오른 단계는 내려가지 않는다.</summary>
        public void RecalculateStage()
        {
            RelationshipStage next = RelationshipStage.Stranger;
            if (affection >= 10) next = RelationshipStage.Acquaintance;
            if (affection >= 20) next = RelationshipStage.Interested;
            if (affection >= 45 && trust >= 30) next = RelationshipStage.Close;
            if (affection >= 70 && trust >= 50) next = RelationshipStage.Dating;
            if (affection >= 90 && trust >= 70) next = RelationshipStage.Special;
            if (next > stage) stage = next;
        }
    }
}
