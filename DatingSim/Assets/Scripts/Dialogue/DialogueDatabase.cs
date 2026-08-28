using System.Collections.Generic;
using UnityEngine;

namespace DatingSim.Dialogue
{
    /// <summary>Resources/Data 아래의 dialogue_*.json 을 전부 읽어 노드 id로 색인한다.</summary>
    public static class DialogueDatabase
    {
        static Dictionary<string, DialogueNode> _nodes;

        public static void Load(bool force = false)
        {
            if (_nodes != null && !force) return;
            _nodes = new Dictionary<string, DialogueNode>();

            var files = Resources.LoadAll<TextAsset>("Data");
            foreach (var file in files)
            {
                if (!file.name.StartsWith("dialogue")) continue;
                var list = JsonUtility.FromJson<DialogueNodeList>(file.text);
                if (list == null || list.nodes == null) continue;

                foreach (var node in list.nodes)
                {
                    if (node == null || string.IsNullOrEmpty(node.id)) continue;
                    if (_nodes.ContainsKey(node.id))
                    {
                        Debug.LogWarning($"[Dialogue] 중복 노드 id: {node.id} ({file.name})");
                        continue;
                    }
                    _nodes[node.id] = node;
                }
            }
            Debug.Log($"[Dialogue] 노드 {_nodes.Count}개 로드");
        }

        public static DialogueNode Get(string id)
        {
            Load();
            if (string.IsNullOrEmpty(id)) return null;
            return _nodes.TryGetValue(id, out var node) ? node : null;
        }
    }
}
