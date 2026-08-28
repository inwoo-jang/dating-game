using System;
using DatingSim.Core;
using UnityEngine;

namespace DatingSim.Dialogue
{
    /// <summary>
    /// 대화 한 편(이벤트)을 처음부터 끝까지 진행시키는 상태 기계.
    /// UI를 직접 만지지 않고 이벤트로만 알린다 — 화면이 바뀌어도 이 클래스는 그대로다.
    /// </summary>
    public class DialogueRunner
    {
        readonly GameState _state;
        readonly string _characterId;

        public DialogueNode Current { get; private set; }

        /// <summary>노드가 바뀔 때마다 (노드, 표시할 최종 텍스트)</summary>
        public event Action<DialogueNode, string> OnNodeChanged;
        /// <summary>선택 결과로 관계 수치가 변했을 때 (affectionDelta, trustDelta)</summary>
        public event Action<int, int, int> OnRelationshipChanged;
        public event Action OnFinished;

        public DialogueRunner(GameState state, string characterId)
        {
            _state = state;
            _characterId = characterId;
        }

        public void Start(string startNodeId) => Goto(startNodeId);

        /// <summary>선택지가 없는 노드에서 화면을 탭했을 때.</summary>
        public void Advance()
        {
            if (Current == null) return;
            if (Current.choices != null && Current.choices.Length > 0) return; // 선택 대기 중
            Goto(Current.next);
        }

        public void Choose(DialogueChoice choice)
        {
            if (choice == null) return;

            var c = _state.GetCharacter(_characterId);
            c.Apply(choice.affection, choice.trust, choice.attraction);
            c.lastInteractionDay = _state.day;
            OnRelationshipChanged?.Invoke(choice.affection, choice.trust, choice.attraction);

            ApplyFlags(choice.setFlags);
            Goto(choice.next);
        }

        /// <summary>플래그/조건을 만족하는 선택지만 화면에 올린다.</summary>
        public bool IsChoiceVisible(DialogueChoice choice)
        {
            if (choice == null) return false;
            if (!string.IsNullOrEmpty(choice.requiredFlag) && !_state.HasFlag(choice.requiredFlag)) return false;
            if (!string.IsNullOrEmpty(choice.forbiddenFlag) && _state.HasFlag(choice.forbiddenFlag)) return false;
            return true;
        }

        void Goto(string nodeId)
        {
            if (string.IsNullOrEmpty(nodeId))
            {
                Current = null;
                OnFinished?.Invoke();
                return;
            }

            var node = DialogueDatabase.Get(nodeId);
            if (node == null)
            {
                Debug.LogError($"[Dialogue] 노드를 찾을 수 없음: {nodeId}");
                Current = null;
                OnFinished?.Invoke();
                return;
            }

            Current = node;
            ApplyFlags(node.setFlags);
            OnNodeChanged?.Invoke(node, ResolveText(node));
        }

        /// <summary>관계가 깊을수록 다른 대사가 나오게 한다. 가장 조건이 높은 variant가 이긴다.</summary>
        string ResolveText(DialogueNode node)
        {
            string result = node.text;
            if (node.variants == null) return Format(result);

            var c = _state.GetCharacter(_characterId);
            int bestScore = -1;
            foreach (var v in node.variants)
            {
                if (v == null) continue;
                if (c.affection < v.minAffection) continue;
                if (c.trust < v.minTrust) continue;
                if (c.attraction < v.minAttraction) continue;
                if (!string.IsNullOrEmpty(v.requiredFlag) && !_state.HasFlag(v.requiredFlag)) continue;

                int score = v.minAffection + v.minTrust + v.minAttraction
                          + (string.IsNullOrEmpty(v.requiredFlag) ? 0 : 1);
                if (score > bestScore)
                {
                    bestScore = score;
                    result = v.text;
                }
            }
            return Format(result);
        }

        /// <summary>대사 안의 {player} 를 플레이어 이름으로 바꾼다.</summary>
        string Format(string text) =>
            string.IsNullOrEmpty(text) ? text : text.Replace("{player}", _state.playerName);

        void ApplyFlags(string[] flags)
        {
            if (flags == null) return;
            foreach (var f in flags) _state.SetFlag(f);
        }
    }
}
