using System.Collections;
using System.Collections.Generic;
using DatingSim.Character;
using DatingSim.Core;
using DatingSim.Dialogue;
using DatingSim.Environment;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DatingSim.UI
{
    /// <summary>대화 화면. 데이터는 DialogueRunner가 굴리고, 이 클래스는 보여주기만 한다.</summary>
    public class DialogueView : MonoBehaviour
    {
        [Header("Visual")]
        public Image background;
        public Image characterImage;

        [Header("Text")]
        public TMP_Text nameText;
        public TMP_Text bodyText;
        public GameObject tapHint;

        [Header("Choices")]
        public RectTransform choiceContainer;
        public ChoiceButtonView choiceTemplate;

        [Header("Typing")]
        public float charInterval = 0.02f;

        readonly List<ChoiceButtonView> _spawned = new List<ChoiceButtonView>();
        DialogueRunner _runner;
        Coroutine _typing;
        string _fullText;

        void Awake()
        {
            if (choiceTemplate != null) choiceTemplate.gameObject.SetActive(false);
        }

        public void Attach(DialogueRunner runner)
        {
            _runner = runner;
            runner.OnNodeChanged += Render;
        }

        /// <summary>대화 패널 아무 곳이나 탭했을 때 호출된다.</summary>
        public void OnTap()
        {
            if (_runner == null) return;

            // 타이핑 중이면 먼저 전부 보여준다.
            if (_typing != null)
            {
                StopCoroutine(_typing);
                _typing = null;
                bodyText.text = _fullText;
                ShowChoicesIfAny();
                return;
            }
            _runner.Advance();
        }

        void Render(DialogueNode node, string text)
        {
            ClearChoices();

            var gm = GameManager.Instance;
            CharacterData data = node.speaker == "narration" || node.speaker == "player"
                ? null
                : gm != null ? gm.GetData(node.speaker) : null;

            if (nameText != null)
            {
                if (node.speaker == "player") nameText.text = gm != null ? gm.State.playerName : "나";
                else if (data != null) nameText.text = data.displayName;
                else nameText.text = string.Empty;
            }

            if (characterImage != null && data != null)
            {
                var sprite = data.GetExpression(node.expression);
                characterImage.sprite = sprite;
                characterImage.enabled = sprite != null;
            }

            ApplyBackground(node.background);

            _fullText = text;
            if (_typing != null) StopCoroutine(_typing);
            _typing = StartCoroutine(TypeRoutine());
        }

        /// <summary>
        /// 3D 세트가 있으면 그걸 쓰고, 없으면 2D 배경 이미지로 넘어간다.
        /// 장소를 하나씩 3D로 바꿔가는 중에도 게임이 안 깨지도록.
        /// </summary>
        void ApplyBackground(string key)
        {
            if (string.IsNullOrEmpty(key)) return;

            var manager = BackgroundManager.Instance;
            if (manager != null && manager.Show(key))
            {
                // 3D가 비쳐 보이도록 2D 배경 판을 치운다.
                if (background != null) background.enabled = false;
                return;
            }

            if (background == null) return;
            background.enabled = true;
            var sprite = Resources.Load<Sprite>($"Backgrounds/{key}");
            if (sprite != null) background.sprite = sprite;
        }

        IEnumerator TypeRoutine()
        {
            if (tapHint != null) tapHint.SetActive(false);
            bodyText.text = string.Empty;

            for (int i = 0; i < _fullText.Length; i++)
            {
                bodyText.text = _fullText.Substring(0, i + 1);
                yield return new WaitForSeconds(charInterval);
            }

            _typing = null;
            ShowChoicesIfAny();
        }

        void ShowChoicesIfAny()
        {
            var node = _runner.Current;
            if (node?.choices == null || node.choices.Length == 0)
            {
                if (tapHint != null) tapHint.SetActive(true);
                return;
            }

            if (tapHint != null) tapHint.SetActive(false);
            foreach (var choice in node.choices)
            {
                if (!_runner.IsChoiceVisible(choice)) continue;

                var button = Instantiate(choiceTemplate, choiceContainer);
                button.gameObject.SetActive(true);
                button.Bind(choice, OnChoiceClicked);
                _spawned.Add(button);
            }
        }

        void OnChoiceClicked(DialogueChoice choice)
        {
            ClearChoices();
            _runner.Choose(choice);
        }

        void ClearChoices()
        {
            foreach (var b in _spawned)
                if (b != null) Destroy(b.gameObject);
            _spawned.Clear();
        }
    }
}
