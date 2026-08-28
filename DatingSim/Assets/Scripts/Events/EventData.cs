using System;
using System.Collections.Generic;
using DatingSim.Core;

namespace DatingSim.Events
{
    /// <summary>이벤트 = 조건 + 시작 대화 노드. (PRD 12)</summary>
    [Serializable]
    public class EventDefinition
    {
        public string id;
        public string characterId;
        public string title;
        public string startNode;

        public int minDay = 1;
        public int maxDay = 99;
        public int minAffection;
        public int minTrust;
        public int minAttraction;
        public int minStage;              // RelationshipStage 정수값
        public string[] requiredFlags;
        public string[] forbiddenFlags;
        public bool repeatable;

        public bool IsAvailable(GameState state)
        {
            if (!repeatable && state.HasPlayed(id)) return false;
            if (state.day < minDay || state.day > maxDay) return false;

            var c = state.GetCharacter(characterId);
            if (c.affection < minAffection) return false;
            if (c.trust < minTrust) return false;
            if (c.attraction < minAttraction) return false;
            if ((int)c.stage < minStage) return false;

            if (requiredFlags != null)
                foreach (var f in requiredFlags)
                    if (!state.HasFlag(f)) return false;

            if (forbiddenFlags != null)
                foreach (var f in forbiddenFlags)
                    if (state.HasFlag(f)) return false;

            return true;
        }
    }

    [Serializable]
    public class EventDefinitionList
    {
        public List<EventDefinition> events = new List<EventDefinition>();
    }
}
