using System;
using System.Collections.Generic;

namespace DatingSim.Prologue
{
    /// <summary>프롤로그 메신저 대화 한 줄.</summary>
    [Serializable]
    public class PrologueMessage
    {
        /// <summary>them | me | card | choice | input | end</summary>
        public string type;
        public string text;
        /// <summary>이 메시지 앞의 대기 시간(초). 0이면 기본값.</summary>
        public float delay;

        // type == "card"
        public string characterId;
        public string cardName;
        public string cardInfo;

        // type == "choice"
        public PrologueChoice[] choices;
    }

    [Serializable]
    public class PrologueChoice
    {
        public string text;
        public string setFlag;
    }

    [Serializable]
    public class PrologueScript
    {
        public string friendName = "지연";
        public string notificationPreview;
        public int notificationMoreCount;
        public List<PrologueMessage> messages = new List<PrologueMessage>();
    }
}
