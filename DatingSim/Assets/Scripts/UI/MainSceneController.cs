using System.Collections.Generic;
using DatingSim.Character;
using DatingSim.Core;
using DatingSim.Dialogue;
using DatingSim.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DatingSim.UI
{
    /// <summary>
    /// Main 씬의 하루 루프: 캐릭터 선택 → 이벤트 → 대화 → 관계 변화 → 하루 종료.
    /// </summary>
    public class MainSceneController : MonoBehaviour
    {
        [Header("Panels")]
        public GameObject selectPanel;
        public GameObject dialoguePanelRoot;

        [Header("Select UI")]
        public TMP_Text dayText;
        public RectTransform selectContainer;
        public Button characterCardTemplate;
        public Button restButton;

        [Header("Dialogue")]
        public DialogueView dialogueView;

        DialogueRunner _runner;
        EventDefinition _currentEvent;
        readonly List<GameObject> _cards = new List<GameObject>();

        void Start()
        {
            if (GameManager.Instance == null)
            {
                Debug.LogError("[Main] GameManager가 없습니다. Boot 씬부터 실행하세요.");
                return;
            }

            DialogueDatabase.Load();
            EventManager.Load();

            if (characterCardTemplate != null) characterCardTemplate.gameObject.SetActive(false);
            if (restButton != null) restButton.onClick.AddListener(OnRest);
            ShowSelect();
        }

        // ---------- 캐릭터 선택 ----------

        void ShowSelect()
        {
            var gm = GameManager.Instance;

            selectPanel.SetActive(true);
            dialoguePanelRoot.SetActive(false);

            if (dayText != null)
                dayText.text = $"Day {gm.State.day} / {GameConfig.FinalDay}";

            ClearCards();
            foreach (var data in gm.characters)
            {
                if (data == null) continue;

                var card = Instantiate(characterCardTemplate, selectContainer);
                card.gameObject.SetActive(true);
                _cards.Add(card.gameObject);

                var state = gm.State.GetCharacter(data.id);
                var nextEvent = EventManager.GetNext(gm.State, data.id);

                var label = card.GetComponentInChildren<TMP_Text>();
                if (label != null)
                {
                    label.text = nextEvent != null
                        ? $"{data.displayName}\n<size=60%>{StageLabel(state.stage)}</size>"
                        : $"{data.displayName}\n<size=60%>오늘은 약속이 없다</size>";
                }

                var image = card.GetComponent<Image>();
                if (image != null) image.color = nextEvent != null ? data.themeColor : Color.gray;

                card.interactable = nextEvent != null;
                string id = data.id;
                card.onClick.AddListener(() => StartEventWith(id));
            }
        }

        static string StageLabel(RelationshipStage stage) => stage switch
        {
            RelationshipStage.Stranger => "아직 잘 모르는 사이",
            RelationshipStage.Acquaintance => "얼굴은 아는 사이",
            RelationshipStage.Interested => "조금 신경 쓰이는 사이",
            RelationshipStage.Close => "가까워진 사이",
            RelationshipStage.Dating => "연인",
            _ => "특별한 사이"
        };

        void ClearCards()
        {
            foreach (var c in _cards) if (c != null) Destroy(c);
            _cards.Clear();
        }

        /// <summary>아무도 만나지 않고 하루를 넘긴다. 만날 사람이 없는 날의 막다른 길을 막아준다.</summary>
        void OnRest()
        {
            var gm = GameManager.Instance;
            gm.EndDay();
            if (gm.State.day <= GameConfig.FinalDay) ShowSelect();
        }

        // ---------- 이벤트 진행 ----------

        void StartEventWith(string characterId)
        {
            var gm = GameManager.Instance;
            _currentEvent = EventManager.GetNext(gm.State, characterId);
            if (_currentEvent == null) return;

            selectPanel.SetActive(false);
            dialoguePanelRoot.SetActive(true);

            _runner = new DialogueRunner(gm.State, characterId);
            _runner.OnFinished += OnEventFinished;
            dialogueView.Attach(_runner);
            _runner.Start(_currentEvent.startNode);
        }

        void OnEventFinished()
        {
            var gm = GameManager.Instance;
            gm.State.MarkPlayed(_currentEvent.id);
            _runner = null;

            gm.EndDay();

            // 엔딩으로 넘어가지 않았다면 다음 날 선택 화면으로.
            if (gm.State.day <= GameConfig.FinalDay) ShowSelect();
        }

        /// <summary>대화 패널의 투명 버튼이 호출한다.</summary>
        public void OnDialogueTap() => dialogueView.OnTap();
    }
}
