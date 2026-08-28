using System;
using System.Collections.Generic;

namespace DatingSim.Dialogue
{
    /// <summary>선택지 하나. 정답/오답이 아니라 "플레이어의 성향"을 표현한다.</summary>
    [Serializable]
    public class DialogueChoice
    {
        public string text;
        public int affection;
        public int trust;
        public int attraction;
        public string next;
        public string[] setFlags;
        /// <summary>이 플래그가 있어야 선택지가 보인다. 비어 있으면 항상 보임.</summary>
        public string requiredFlag;
        public string forbiddenFlag;
    }

    /// <summary>호감도에 따라 같은 노드의 대사가 바뀐다. (PRD 5.3 / 29)</summary>
    [Serializable]
    public class DialogueVariant
    {
        public int minAffection;
        public int minTrust;
        public int minAttraction;
        public string requiredFlag;
        public string text;
    }

    [Serializable]
    public class DialogueNode
    {
        public string id;
        /// <summary>캐릭터 id / "player" / "narration"</summary>
        public string speaker;
        public string text;
        public string expression;
        public string background;
        public string[] setFlags;
        public DialogueVariant[] variants;
        public DialogueChoice[] choices;
        /// <summary>선택지가 없을 때 다음 노드. 비어 있으면 이벤트 종료.</summary>
        public string next;
    }

    [Serializable]
    public class DialogueNodeList
    {
        public List<DialogueNode> nodes = new List<DialogueNode>();
    }
}
