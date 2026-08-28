using System;
using System.Collections.Generic;
using DatingSim.Character;

namespace DatingSim.Core
{
    /// <summary>세이브 파일에 그대로 들어가는 게임 전체 상태.</summary>
    [Serializable]
    public class GameState
    {
        public string playerName = "나";
        public int day = 1;
        public int energy = 3;

        public List<CharacterState> characters = new List<CharacterState>();
        /// <summary>캐릭터가 "기억"하는 플래그. 예: likesCoffee, teasedMale01</summary>
        public List<string> flags = new List<string>();
        /// <summary>이미 재생한 이벤트 id. 중복 재생 방지용.</summary>
        public List<string> playedEvents = new List<string>();

        public CharacterState GetCharacter(string id)
        {
            foreach (var c in characters)
                if (c.id == id) return c;

            var created = new CharacterState(id);
            characters.Add(created);
            return created;
        }

        public bool HasFlag(string flag) => !string.IsNullOrEmpty(flag) && flags.Contains(flag);

        public void SetFlag(string flag)
        {
            if (string.IsNullOrEmpty(flag) || flags.Contains(flag)) return;
            flags.Add(flag);
        }

        public bool HasPlayed(string eventId) => playedEvents.Contains(eventId);

        public void MarkPlayed(string eventId)
        {
            if (!playedEvents.Contains(eventId)) playedEvents.Add(eventId);
        }
    }
}
