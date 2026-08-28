using System.Collections;
using System.Text;
using DatingSim.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DatingSim.Prologue
{
    /// <summary>
    /// 게임의 첫 화면. 알림 배너 → 메신저 대화 → 이름 입력 → Main.
    /// 타이틀 화면 대신 이걸 먼저 보여줘서 "친구가 소개해준다"는 상황부터 시작한다.
    /// </summary>
    public class PrologueView : MonoBehaviour
    {
        [Header("Notification")]
        public GameObject notificationPanel;
        public TMP_Text notifSender;
        public TMP_Text notifBody;
        public TMP_Text notifMore;
        public Button notificationButton;

        [Header("Chat")]
        public GameObject chatPanel;
        public TMP_Text headerName;
        public ScrollRect scroll;
        public RectTransform content;
        public Button fastForwardButton;

        [Header("Templates")]
        public RectTransform rowThemTemplate;
        public RectTransform rowMeTemplate;
        public RectTransform cardTemplate;
        public RectTransform choiceRowTemplate;

        [Header("Input")]
        public GameObject inputBar;
        public TMP_InputField nameInput;
        public Button sendButton;

        [Header("Start")]
        public Button startButton;

        [Header("Tuning")]
        public float messageDelay = 0.7f;
        public float maxBubbleWidth = 560f;

        PrologueScript _script;
        int _index;
        bool _waiting;      // 선택지 / 이름 입력 대기
        bool _skipping;

        void Start()
        {
            _script = LoadScript();
            if (_script == null) { GoToMain(); return; }

            if (headerName != null) headerName.text = _script.friendName;
            if (notifSender != null) notifSender.text = _script.friendName;
            if (notifBody != null) notifBody.text = _script.notificationPreview;
            if (notifMore != null) notifMore.text = $"+ {_script.notificationMoreCount}개의 메시지";

            HideTemplates();
            chatPanel.SetActive(false);
            inputBar.SetActive(false);
            startButton.gameObject.SetActive(false);
            notificationPanel.SetActive(true);

            notificationButton.onClick.AddListener(OpenChat);
            if (fastForwardButton != null) fastForwardButton.onClick.AddListener(() => _skipping = true);
            if (sendButton != null) sendButton.onClick.AddListener(SubmitName);
            if (nameInput != null) nameInput.onSubmit.AddListener(_ => SubmitName());
            startButton.onClick.AddListener(GoToMain);
        }

        static PrologueScript LoadScript()
        {
            var asset = Resources.Load<TextAsset>("Data/prologue");
            if (asset == null)
            {
                Debug.LogError("[Prologue] Resources/Data/prologue.json 을 찾을 수 없습니다.");
                return null;
            }
            return JsonUtility.FromJson<PrologueScript>(asset.text);
        }

        void HideTemplates()
        {
            rowThemTemplate.gameObject.SetActive(false);
            rowMeTemplate.gameObject.SetActive(false);
            cardTemplate.gameObject.SetActive(false);
            choiceRowTemplate.gameObject.SetActive(false);
        }

        void OpenChat()
        {
            notificationPanel.SetActive(false);
            chatPanel.SetActive(true);
            StartCoroutine(PlayRoutine());
        }

        IEnumerator PlayRoutine()
        {
            while (_index < _script.messages.Count)
            {
                var msg = _script.messages[_index];
                _index++;

                float wait = msg.delay > 0 ? msg.delay : messageDelay;
                if (!_skipping)
                {
                    float t = 0;
                    while (t < wait && !_skipping) { t += Time.deltaTime; yield return null; }
                }

                switch (msg.type)
                {
                    case "them": AddBubble(rowThemTemplate, Format(msg.text)); break;
                    case "me":   AddBubble(rowMeTemplate, Format(msg.text)); break;
                    case "card": AddCard(msg); break;

                    case "choice":
                        _waiting = true;
                        ShowChoices(msg);
                        while (_waiting) yield return null;
                        break;

                    case "input":
                        AddBubble(rowThemTemplate, Format(msg.text));
                        _skipping = false;
                        ScrollToBottom();
                        yield return AskNameRoutine();
                        break;

                    case "end":
                        startButton.gameObject.SetActive(true);
                        ScrollToBottom();
                        yield break;
                }
                ScrollToBottom();
            }
            startButton.gameObject.SetActive(true);
        }

        string Format(string text)
        {
            var gm = GameManager.Instance;
            string player = gm != null ? gm.State.playerName : "나";
            return string.IsNullOrEmpty(text) ? text : text.Replace("{player}", player);
        }

        // ---------- 말풍선 ----------

        void AddBubble(RectTransform template, string text)
        {
            var row = Instantiate(template, content);
            row.gameObject.SetActive(true);

            var tmp = row.GetComponentInChildren<TMP_Text>();
            if (tmp == null) return;

            tmp.text = text;

            // 짧은 메시지는 짧은 말풍선으로. 카톡의 리듬이 여기서 나온다.
            var size = tmp.GetPreferredValues(text, maxBubbleWidth, 0);
            var layout = tmp.GetComponent<LayoutElement>();
            if (layout != null)
            {
                layout.preferredWidth = Mathf.Min(size.x, maxBubbleWidth);
                layout.preferredHeight = size.y;
            }
        }

        void AddCard(PrologueMessage msg)
        {
            var row = Instantiate(cardTemplate, content);
            row.gameObject.SetActive(true);

            var card = row.GetComponentInChildren<PrologueCardView>();
            if (card == null) return;

            if (card.nameText != null) card.nameText.text = msg.cardName;
            if (card.infoText != null) card.infoText.text = msg.cardInfo;

            var gm = GameManager.Instance;
            var data = gm != null ? gm.GetData(msg.characterId) : null;
            if (card.portrait != null && data != null)
            {
                var sprite = data.GetExpression("smile") ?? data.GetExpression("neutral");
                card.portrait.sprite = sprite;
                card.portrait.enabled = sprite != null;
            }
        }

        void ShowChoices(PrologueMessage msg)
        {
            if (msg.choices == null || msg.choices.Length == 0) { _waiting = false; return; }

            var row = Instantiate(choiceRowTemplate, content);
            row.gameObject.SetActive(true);
            ScrollToBottom();

            var buttons = row.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                if (i >= msg.choices.Length) { buttons[i].gameObject.SetActive(false); continue; }

                var choice = msg.choices[i];
                buttons[i].gameObject.SetActive(true);
                var label = buttons[i].GetComponentInChildren<TMP_Text>();
                if (label != null) label.text = choice.text;

                buttons[i].onClick.AddListener(() =>
                {
                    Destroy(row.gameObject);
                    AddBubble(rowMeTemplate, choice.text);
                    if (!string.IsNullOrEmpty(choice.setFlag) && GameManager.Instance != null)
                        GameManager.Instance.State.SetFlag(choice.setFlag);
                    _waiting = false;
                    ScrollToBottom();
                });
            }
        }

        /// <summary>
        /// 이름을 받는다. WebGL에서는 Unity 입력창 대신 진짜 HTML input을 띄운다.
        /// Unity의 InputField가 브라우저 IME 조합을 못 받아 한글이 낱자로 깨지기 때문이다.
        /// </summary>
        IEnumerator AskNameRoutine()
        {
            _waiting = true;

#if UNITY_WEBGL && !UNITY_EDITOR
            NativeInput.Open("이름 입력", 8);
            while (!NativeInput.IsDone()) yield return null;

            string typed = NativeInput.GetValue();
            NativeInput.Close();
            CommitName(typed);
#else
            inputBar.SetActive(true);
            nameInput.text = string.Empty;
            nameInput.ActivateInputField();
            while (_waiting) yield return null;
#endif
        }

        /// <summary>Unity 입력창(에디터·데스크톱)에서 전송 버튼을 눌렀을 때.</summary>
        void SubmitName()
        {
            if (!_waiting || !inputBar.activeSelf) return;
            CommitName(nameInput.text);
        }

        void CommitName(string typed)
        {
            string name = string.IsNullOrWhiteSpace(typed) ? "나" : typed.Trim();

            // 분해형(NFD) 한글이 들어오면 TMP가 자모를 낱자로 그린다. 조합형으로 맞춘다.
            name = name.Normalize(NormalizationForm.FormC);

            var gm = GameManager.Instance;
            if (gm != null) gm.State.playerName = name;

            inputBar.SetActive(false);
            AddBubble(rowMeTemplate, name);
            _waiting = false;
            ScrollToBottom();
        }

        void ScrollToBottom()
        {
            Canvas.ForceUpdateCanvases();
            if (scroll != null) scroll.verticalNormalizedPosition = 0f;
        }

        void GoToMain()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            // 프롤로그에서 정한 이름과 플래그를 유지한 채 새 게임을 시작한다.
            string name = gm.State.playerName;
            var flags = gm.State.flags;

            gm.NewGame(name);
            foreach (var f in flags) gm.State.SetFlag(f);

            gm.GoToMain();
        }
    }
}
