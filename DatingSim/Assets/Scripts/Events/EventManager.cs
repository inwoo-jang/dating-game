using System.Collections.Generic;
using DatingSim.Core;
using UnityEngine;

namespace DatingSim.Events
{
    /// <summary>Resources/Data/events.json 을 읽고, 현재 상태에서 가능한 이벤트를 고른다.</summary>
    public static class EventManager
    {
        static List<EventDefinition> _events;

        public static void Load(bool force = false)
        {
            if (_events != null && !force) return;
            _events = new List<EventDefinition>();

            var files = Resources.LoadAll<TextAsset>("Data");
            foreach (var file in files)
            {
                if (!file.name.StartsWith("events")) continue;
                var list = JsonUtility.FromJson<EventDefinitionList>(file.text);
                if (list?.events != null) _events.AddRange(list.events);
            }
            Debug.Log($"[Events] 이벤트 {_events.Count}개 로드");
        }

        /// <summary>해당 캐릭터에게 지금 열려 있는 이벤트 중 가장 앞선 것 하나.</summary>
        public static EventDefinition GetNext(GameState state, string characterId)
        {
            Load();
            foreach (var e in _events)
            {
                if (e.characterId != characterId) continue;
                if (e.IsAvailable(state)) return e;
            }
            return null;
        }

        public static bool HasAny(GameState state, string characterId) => GetNext(state, characterId) != null;
    }
}
