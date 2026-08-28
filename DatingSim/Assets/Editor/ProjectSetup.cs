using System.Collections.Generic;
using System.IO;
using DatingSim.Character;
using DatingSim.Core;
using DatingSim.Prologue;
using DatingSim.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DatingSim.EditorTools
{
    /// <summary>
    /// 메뉴: Tools ▸ DatingSim ▸ Build Project Skeleton
    /// 캐릭터 애셋 3개 + Boot/Title/Main/Ending 씬 4개를 만들고 Build Settings에 등록한다.
    /// 여러 번 눌러도 안전하다(씬은 덮어쓴다).
    /// </summary>
    public static class ProjectSetup
    {
        const string ScenePath = "Assets/Scenes";
        const string CharacterPath = "Assets/Data/Characters";
        static readonly Vector2 Reference = new Vector2(1080, 1920);

        static TMP_FontAsset _font;
        static TMP_FontAsset Font => _font != null
            ? _font
            : _font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontSetup.FontAssetPath);

        [MenuItem("Tools/DatingSim/Build Project Skeleton")]
        public static void BuildAll()
        {
            // 이 작업은 씬을 처음부터 다시 만든다. 손으로 편집한 내용은 사라진다.
            if (Directory.Exists(ScenePath) && Directory.GetFiles(ScenePath, "*.unity").Length > 0
                && !Application.isBatchMode)
            {
                bool proceed = EditorUtility.DisplayDialog(
                    "씬을 다시 만듭니다",
                    "Boot / Title / Prologue / Main / Ending 씬을 처음 상태로 새로 만듭니다.\n\n" +
                    "에디터에서 직접 편집한 내용(오브젝트 추가, 위치 조정, 컴포넌트 설정)은 모두 사라집니다.\n\n" +
                    "계속할까요?",
                    "새로 만들기", "취소");
                if (!proceed) return;
            }

            EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
            _font = null;

            var characters = CreateCharacterAssets();
            BuildBootScene(characters);
            BuildTitleScene();
            BuildPrologueScene();
            BuildMainScene();
            BuildEndingScene();
            RegisterScenes();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.OpenScene($"{ScenePath}/Boot.unity");
            Debug.Log("[DatingSim] 스켈레톤 생성 완료. Boot 씬에서 Play 하세요.");
        }

        // ------------------------------------------------------------ 캐릭터 애셋

        static List<CharacterData> CreateCharacterAssets()
        {
            Directory.CreateDirectory(CharacterPath);
            var defs = new (string id, string name, string tagline, Color color)[]
            {
                ("male01", "우주", "강아지상 / 빠르게 다가오는 타입", new Color(1.00f, 0.65f, 0.62f)),
                ("male02", "민석", "모델형 / 감정을 잘 안 드러내는 타입", new Color(0.55f, 0.62f, 0.78f)),
                ("male03", "하준", "지적인 인상 / 대화로 깊어지는 타입", new Color(0.62f, 0.75f, 0.66f)),
            };

            var list = new List<CharacterData>();
            foreach (var d in defs)
            {
                string path = $"{CharacterPath}/{d.id}.asset";
                var asset = AssetDatabase.LoadAssetAtPath<CharacterData>(path);
                if (asset == null)
                {
                    asset = ScriptableObject.CreateInstance<CharacterData>();
                    AssetDatabase.CreateAsset(asset, path);
                }
                asset.id = d.id;
                asset.displayName = d.name;
                asset.tagline = d.tagline;
                asset.themeColor = d.color;
                if (asset.expressions == null || asset.expressions.Length == 0)
                {
                    asset.expressions = new[]
                    {
                        new ExpressionSprite { key = "neutral" },
                        new ExpressionSprite { key = "smile" },
                        new ExpressionSprite { key = "serious" },
                    };
                }
                EditorUtility.SetDirty(asset);
                list.Add(asset);
            }
            return list;
        }

        // ------------------------------------------------------------ 씬

        static void BuildBootScene(List<CharacterData> characters)
        {
            var scene = NewScene();

            var gm = new GameObject("GameManager").AddComponent<GameManager>();
            gm.characters = characters;

            var boot = new GameObject("Bootstrap");
            boot.AddComponent<Bootstrap>();

            var canvas = CreateCanvas(out _);
            var label = CreateText(canvas.transform, "Loading", "로딩 중…", 48, TextAlignmentOptions.Center);
            Stretch(label.rectTransform);

            SaveScene(scene, "Boot");
        }

        static void BuildTitleScene()
        {
            var scene = NewScene();
            var canvas = CreateCanvas(out _);

            var bg = CreateImage(canvas.transform, "Background", new Color(0.09f, 0.08f, 0.11f));
            Stretch(bg.rectTransform);

            var title = CreateText(canvas.transform, "Title", "7일의 거리", 92, TextAlignmentOptions.Center);
            Anchor(title.rectTransform, new Vector2(0.5f, 0.78f), new Vector2(900, 160));

            var subtitle = CreateText(canvas.transform, "Subtitle", "세 사람. 일곱 번의 선택.", 40, TextAlignmentOptions.Center);
            subtitle.color = new Color(1, 1, 1, 0.6f);
            Anchor(subtitle.rectTransform, new Vector2(0.5f, 0.70f), new Vector2(900, 80));

            var newGame = CreateButton(canvas.transform, "NewGameButton", "새로 시작", new Color(0.85f, 0.45f, 0.5f));
            Anchor(newGame.GetComponent<RectTransform>(), new Vector2(0.5f, 0.37f), new Vector2(700, 130));

            var cont = CreateButton(canvas.transform, "ContinueButton", "이어서 하기", new Color(0.28f, 0.28f, 0.34f));
            Anchor(cont.GetComponent<RectTransform>(), new Vector2(0.5f, 0.27f), new Vector2(700, 130));

            var view = canvas.gameObject.AddComponent<TitleView>();
            view.newGameButton = newGame;
            view.continueButton = cont;

            SaveScene(scene, "Title");
        }

        /// <summary>
        /// 게임의 첫 화면 — 친구에게서 온 메신저 알림, 그리고 소개팅 대화.
        /// 카톡 룩(하늘색 배경 / 노란 내 말풍선)은 장르 관습으로만 차용하고
        /// 실제 브랜드 로고나 이름은 쓰지 않는다.
        /// </summary>
        static void BuildPrologueScene()
        {
            var scene = NewScene();
            var canvas = CreateCanvas(out _);

            var chatBlue = new Color(0.70f, 0.78f, 0.85f);
            var barBlue  = new Color(0.60f, 0.69f, 0.78f);
            var myYellow = new Color(0.996f, 0.898f, 0.0f);
            var ink      = new Color(0.10f, 0.10f, 0.12f);

            // ---------- 채팅방 ----------
            var chatPanel = CreateImage(canvas.transform, "ChatPanel", chatBlue);
            Stretch(chatPanel.rectTransform);

            var headerBar = CreateImage(chatPanel.transform, "HeaderBar", barBlue);
            var hbRect = headerBar.rectTransform;
            hbRect.anchorMin = new Vector2(0, 1); hbRect.anchorMax = new Vector2(1, 1);
            hbRect.pivot = new Vector2(0.5f, 1);
            hbRect.offsetMin = new Vector2(0, -170); hbRect.offsetMax = Vector2.zero;

            var headerName = CreateText(headerBar.transform, "HeaderName", "지연", 48, TextAlignmentOptions.Center);
            headerName.color = ink;
            Stretch(headerName.rectTransform, 24);

            // 스크롤 영역
            var scrollGo = new GameObject("ChatScroll", typeof(RectTransform), typeof(ScrollRect), typeof(RectMask2D));
            scrollGo.transform.SetParent(chatPanel.transform, false);
            var scRect = scrollGo.GetComponent<RectTransform>();
            scRect.anchorMin = new Vector2(0, 0); scRect.anchorMax = new Vector2(1, 1);
            scRect.offsetMin = new Vector2(0, 160); scRect.offsetMax = new Vector2(0, -170);

            var contentGo = new GameObject("Content", typeof(RectTransform));
            contentGo.transform.SetParent(scrollGo.transform, false);
            var contentRect = contentGo.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1); contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.offsetMin = new Vector2(0, 0); contentRect.offsetMax = new Vector2(0, 0);

            var contentLayout = contentGo.AddComponent<VerticalLayoutGroup>();
            contentLayout.spacing = 14;
            contentLayout.padding = new RectOffset(28, 28, 28, 28);
            contentLayout.childControlWidth = true;
            contentLayout.childControlHeight = true;
            contentLayout.childForceExpandWidth = true;
            contentLayout.childForceExpandHeight = false;
            var fitter = contentGo.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = scrollGo.GetComponent<ScrollRect>();
            scroll.content = contentRect;
            scroll.viewport = scRect;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40;

            // 말풍선 템플릿
            var rowThem = CreateBubbleRow(contentGo.transform, "RowThem", Color.white, ink, TextAnchor.UpperLeft);
            var rowMe   = CreateBubbleRow(contentGo.transform, "RowMe", myYellow, ink, TextAnchor.UpperRight);

            // 프로필 카드 템플릿
            var cardRow = CreateCardRow(contentGo.transform, ink);

            // 선택지 템플릿
            var choiceRow = CreateChoiceRow(contentGo.transform, myYellow, ink);

            // 빨리감기
            var ffButton = CreateButton(chatPanel.transform, "FastForwardButton", "▶▶", new Color(0, 0, 0, 0.25f));
            var ffRect = ffButton.GetComponent<RectTransform>();
            ffRect.anchorMin = new Vector2(1, 1); ffRect.anchorMax = new Vector2(1, 1);
            ffRect.pivot = new Vector2(1, 1);
            ffRect.sizeDelta = new Vector2(130, 80);
            ffRect.anchoredPosition = new Vector2(-24, -200);

            // 입력 바
            var inputBar = CreateImage(chatPanel.transform, "InputBar", Color.white);
            var ibRect = inputBar.rectTransform;
            ibRect.anchorMin = new Vector2(0, 0); ibRect.anchorMax = new Vector2(1, 0);
            ibRect.pivot = new Vector2(0.5f, 0);
            ibRect.offsetMin = Vector2.zero; ibRect.offsetMax = new Vector2(0, 155);

            var nameField = CreateInputField(inputBar.transform, "NameInput", "이름 입력");
            var nfRect = nameField.GetComponent<RectTransform>();
            nfRect.anchorMin = new Vector2(0, 0.5f); nfRect.anchorMax = new Vector2(1, 0.5f);
            nfRect.pivot = new Vector2(0.5f, 0.5f);
            nfRect.offsetMin = new Vector2(28, -55); nfRect.offsetMax = new Vector2(-210, 55);
            var nfImage = nameField.GetComponent<Image>();
            if (nfImage != null) nfImage.color = new Color(0, 0, 0, 0.06f);
            foreach (var t in nameField.GetComponentsInChildren<TMP_Text>(true)) t.color = ink;
            if (nameField.placeholder is TMP_Text ph) ph.color = new Color(0, 0, 0, 0.3f);

            var sendButton = CreateButton(inputBar.transform, "SendButton", "전송", myYellow);
            var sbRect = sendButton.GetComponent<RectTransform>();
            sbRect.anchorMin = new Vector2(1, 0.5f); sbRect.anchorMax = new Vector2(1, 0.5f);
            sbRect.pivot = new Vector2(1, 0.5f);
            sbRect.sizeDelta = new Vector2(160, 110);
            sbRect.anchoredPosition = new Vector2(-28, 0);
            var sbLabel = sendButton.GetComponentInChildren<TMP_Text>();
            if (sbLabel != null) sbLabel.color = ink;

            // 시작 버튼
            var startButton = CreateButton(chatPanel.transform, "StartButton", "연락처 받기", new Color(0.85f, 0.45f, 0.5f));
            Anchor(startButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0.08f), new Vector2(760, 140));

            // ---------- 알림 배너 (진짜 첫 화면) ----------
            var notif = CreateImage(canvas.transform, "NotificationPanel", new Color(0.05f, 0.05f, 0.07f, 0.97f));
            Stretch(notif.rectTransform);

            var hint = CreateText(notif.transform, "Hint", "탭해서 확인", 34, TextAlignmentOptions.Center);
            hint.color = new Color(1, 1, 1, 0.35f);
            Anchor(hint.rectTransform, new Vector2(0.5f, 0.30f), new Vector2(700, 60));

            var bannerButton = CreateButton(notif.transform, "NotificationButton", "", new Color(1f, 1f, 1f, 0.94f));
            var bbRect = bannerButton.GetComponent<RectTransform>();
            Anchor(bbRect, new Vector2(0.5f, 0.62f), new Vector2(940, 320));
            var bannerLabel = bannerButton.GetComponentInChildren<TMP_Text>();
            if (bannerLabel != null) Object.DestroyImmediate(bannerLabel.gameObject);

            var notifSender = CreateText(bannerButton.transform, "NotifSender", "지연", 44, TextAlignmentOptions.TopLeft);
            notifSender.color = ink;
            notifSender.fontStyle = FontStyles.Bold;
            var nsRect = notifSender.rectTransform;
            nsRect.anchorMin = new Vector2(0, 1); nsRect.anchorMax = new Vector2(1, 1);
            nsRect.pivot = new Vector2(0.5f, 1);
            nsRect.offsetMin = new Vector2(44, -110); nsRect.offsetMax = new Vector2(-44, -34);

            var notifBody = CreateText(bannerButton.transform, "NotifBody", "야 너 소개받을래?", 42, TextAlignmentOptions.TopLeft);
            notifBody.color = ink;
            var nbRect = notifBody.rectTransform;
            nbRect.anchorMin = new Vector2(0, 1); nbRect.anchorMax = new Vector2(1, 1);
            nbRect.pivot = new Vector2(0.5f, 1);
            nbRect.offsetMin = new Vector2(44, -200); nbRect.offsetMax = new Vector2(-44, -120);

            var notifMore = CreateText(bannerButton.transform, "NotifMore", "+ 3개의 메시지", 36, TextAlignmentOptions.BottomLeft);
            notifMore.color = new Color(0, 0, 0, 0.45f);
            var nmRect = notifMore.rectTransform;
            nmRect.anchorMin = new Vector2(0, 0); nmRect.anchorMax = new Vector2(1, 0);
            nmRect.pivot = new Vector2(0.5f, 0);
            nmRect.offsetMin = new Vector2(44, 34); nmRect.offsetMax = new Vector2(-44, 110);

            // ---------- 배선 ----------
            var view = canvas.gameObject.AddComponent<PrologueView>();
            view.notificationPanel = notif.gameObject;
            view.notifSender = notifSender;
            view.notifBody = notifBody;
            view.notifMore = notifMore;
            view.notificationButton = bannerButton;
            view.chatPanel = chatPanel.gameObject;
            view.headerName = headerName;
            view.scroll = scroll;
            view.content = contentRect;
            view.fastForwardButton = ffButton;
            view.rowThemTemplate = rowThem;
            view.rowMeTemplate = rowMe;
            view.cardTemplate = cardRow;
            view.choiceRowTemplate = choiceRow;
            view.inputBar = inputBar.gameObject;
            view.nameInput = nameField;
            view.sendButton = sendButton;
            view.startButton = startButton;

            SaveScene(scene, "Prologue");
        }

        /// <summary>말풍선 한 줄 템플릿. 짧은 글은 짧은 말풍선이 되도록 LayoutElement로 폭을 제어한다.</summary>
        static RectTransform CreateBubbleRow(Transform parent, string name, Color bubbleColor, Color textColor, TextAnchor align)
        {
            var row = new GameObject(name, typeof(RectTransform));
            row.transform.SetParent(parent, false);
            var rowLayout = row.AddComponent<HorizontalLayoutGroup>();
            rowLayout.childAlignment = align;
            rowLayout.childControlWidth = true;
            rowLayout.childControlHeight = true;
            rowLayout.childForceExpandWidth = false;
            rowLayout.childForceExpandHeight = false;
            var rowFitter = row.AddComponent<ContentSizeFitter>();
            rowFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var bubble = CreateImage(row.transform, "Bubble", bubbleColor);
            var bubbleLayout = bubble.gameObject.AddComponent<HorizontalLayoutGroup>();
            bubbleLayout.padding = new RectOffset(26, 26, 18, 20);
            bubbleLayout.childControlWidth = true;
            bubbleLayout.childControlHeight = true;
            bubbleLayout.childForceExpandWidth = false;
            bubbleLayout.childForceExpandHeight = false;

            var text = CreateText(bubble.transform, "Text", "", 38, TextAlignmentOptions.TopLeft);
            text.color = textColor;
            text.gameObject.AddComponent<LayoutElement>();

            row.SetActive(false);
            return row.GetComponent<RectTransform>();
        }

        /// <summary>메신저 안에 뜨는 프로필 카드 템플릿.</summary>
        static RectTransform CreateCardRow(Transform parent, Color ink)
        {
            var row = new GameObject("RowCard", typeof(RectTransform));
            row.transform.SetParent(parent, false);
            var rowLayout = row.AddComponent<HorizontalLayoutGroup>();
            rowLayout.childAlignment = TextAnchor.UpperLeft;
            rowLayout.childControlWidth = true;
            rowLayout.childControlHeight = true;
            rowLayout.childForceExpandWidth = false;
            rowLayout.childForceExpandHeight = false;

            var card = CreateImage(row.transform, "Card", Color.white);
            var cardElement = card.gameObject.AddComponent<LayoutElement>();
            cardElement.preferredWidth = 640;
            cardElement.preferredHeight = 260;

            // 썸네일 — 인물 사진 위쪽(얼굴)만 보이도록 마스크로 잘라낸다.
            var maskGo = new GameObject("PortraitMask", typeof(RectTransform), typeof(RectMask2D));
            maskGo.transform.SetParent(card.transform, false);
            var maskRect = maskGo.GetComponent<RectTransform>();
            maskRect.anchorMin = new Vector2(0, 0.5f); maskRect.anchorMax = new Vector2(0, 0.5f);
            maskRect.pivot = new Vector2(0, 0.5f);
            maskRect.sizeDelta = new Vector2(200, 200);
            maskRect.anchoredPosition = new Vector2(30, 0);

            var portrait = CreateImage(maskGo.transform, "Portrait", Color.white);
            portrait.preserveAspect = true;
            portrait.enabled = false;
            var pRect = portrait.rectTransform;
            pRect.anchorMin = new Vector2(0.5f, 1); pRect.anchorMax = new Vector2(0.5f, 1);
            pRect.pivot = new Vector2(0.5f, 1);
            pRect.sizeDelta = new Vector2(200, 300);
            pRect.anchoredPosition = new Vector2(0, 14);

            var nameText = CreateText(card.transform, "Name", "", 42, TextAlignmentOptions.TopLeft);
            nameText.color = ink;
            nameText.fontStyle = FontStyles.Bold;
            var ntRect = nameText.rectTransform;
            ntRect.anchorMin = new Vector2(0, 1); ntRect.anchorMax = new Vector2(1, 1);
            ntRect.pivot = new Vector2(0.5f, 1);
            ntRect.offsetMin = new Vector2(258, -86); ntRect.offsetMax = new Vector2(-24, -26);

            var infoText = CreateText(card.transform, "Info", "", 32, TextAlignmentOptions.TopLeft);
            infoText.color = new Color(0, 0, 0, 0.62f);
            infoText.lineSpacing = 12;
            var itRect = infoText.rectTransform;
            itRect.anchorMin = new Vector2(0, 0); itRect.anchorMax = new Vector2(1, 1);
            itRect.offsetMin = new Vector2(258, 24); itRect.offsetMax = new Vector2(-24, -92);

            var cardView = card.gameObject.AddComponent<PrologueCardView>();
            cardView.portrait = portrait;
            cardView.nameText = nameText;
            cardView.infoText = infoText;

            row.SetActive(false);
            return row.GetComponent<RectTransform>();
        }

        /// <summary>답장 선택지 3개가 들어가는 줄.</summary>
        static RectTransform CreateChoiceRow(Transform parent, Color color, Color ink)
        {
            var row = new GameObject("RowChoice", typeof(RectTransform));
            row.transform.SetParent(parent, false);
            var layout = row.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 12;
            layout.childAlignment = TextAnchor.UpperRight;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            var fit = row.AddComponent<ContentSizeFitter>();
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            for (int i = 0; i < 3; i++)
            {
                var button = CreateButton(row.transform, $"Choice{i}", "선택지", color);
                var element = button.gameObject.AddComponent<LayoutElement>();
                element.preferredWidth = 620;
                element.preferredHeight = 104;
                var label = button.GetComponentInChildren<TMP_Text>();
                if (label != null) { label.color = ink; label.fontSize = 36; }
            }

            row.SetActive(false);
            return row.GetComponent<RectTransform>();
        }

        static void BuildMainScene()
        {
            var scene = NewScene();
            var canvas = CreateCanvas(out _);

            // --- 배경 + 캐릭터 (화면에서 가장 크게)
            var background = CreateImage(canvas.transform, "Background", new Color(0.13f, 0.12f, 0.15f));
            Stretch(background.rectTransform);

            var characterImage = CreateImage(canvas.transform, "CharacterImage", Color.white);
            characterImage.preserveAspect = true;
            characterImage.enabled = false;
            var cRect = characterImage.rectTransform;
            cRect.anchorMin = new Vector2(0.5f, 0.30f);
            cRect.anchorMax = new Vector2(0.5f, 1f);
            cRect.pivot = new Vector2(0.5f, 0.5f);
            cRect.offsetMin = new Vector2(-540, 0);
            cRect.offsetMax = new Vector2(540, 0);

            // --- 대화 영역
            var dialogueRoot = new GameObject("DialogueRoot", typeof(RectTransform));
            dialogueRoot.transform.SetParent(canvas.transform, false);
            Stretch(dialogueRoot.GetComponent<RectTransform>());

            var panel = CreateImage(dialogueRoot.transform, "DialoguePanel", new Color(0.05f, 0.05f, 0.07f, 0.88f));
            var pRect = panel.rectTransform;
            pRect.anchorMin = new Vector2(0, 0.16f);
            pRect.anchorMax = new Vector2(1, 0.40f);
            pRect.offsetMin = new Vector2(40, 0);
            pRect.offsetMax = new Vector2(-40, 0);

            var tapButton = panel.gameObject.AddComponent<Button>();
            tapButton.transition = Selectable.Transition.None;

            var nameText = CreateText(panel.transform, "NameText", "", 46, TextAlignmentOptions.Left);
            nameText.color = new Color(1f, 0.78f, 0.75f);
            var nRect = nameText.rectTransform;
            nRect.anchorMin = new Vector2(0, 1); nRect.anchorMax = new Vector2(1, 1);
            nRect.pivot = new Vector2(0.5f, 1);
            nRect.offsetMin = new Vector2(40, -100); nRect.offsetMax = new Vector2(-40, -24);

            var bodyText = CreateText(panel.transform, "DialogueText", "", 40, TextAlignmentOptions.TopLeft);
            var bRect = bodyText.rectTransform;
            bRect.anchorMin = Vector2.zero; bRect.anchorMax = Vector2.one;
            bRect.offsetMin = new Vector2(40, 40); bRect.offsetMax = new Vector2(-40, -110);

            var tapHint = CreateText(panel.transform, "TapHint", "▼", 34, TextAlignmentOptions.Right);
            tapHint.color = new Color(1, 1, 1, 0.5f);
            var hRect = tapHint.rectTransform;
            hRect.anchorMin = new Vector2(1, 0); hRect.anchorMax = new Vector2(1, 0);
            hRect.pivot = new Vector2(1, 0);
            hRect.anchoredPosition = new Vector2(-30, 20);
            hRect.sizeDelta = new Vector2(80, 50);

            // --- 선택지
            var choiceContainer = new GameObject("ChoiceContainer", typeof(RectTransform));
            choiceContainer.transform.SetParent(dialogueRoot.transform, false);
            var chRect = choiceContainer.GetComponent<RectTransform>();
            chRect.anchorMin = new Vector2(0, 0); chRect.anchorMax = new Vector2(1, 0.16f);
            chRect.offsetMin = new Vector2(40, 30); chRect.offsetMax = new Vector2(-40, 0);
            var layout = choiceContainer.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 16;
            layout.childForceExpandHeight = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childControlWidth = true;
            layout.childAlignment = TextAnchor.LowerCenter;

            var choiceTemplateButton = CreateButton(choiceContainer.transform, "ChoiceTemplate", "선택지", new Color(0.20f, 0.20f, 0.26f, 0.95f));
            var ctRect = choiceTemplateButton.GetComponent<RectTransform>();
            ctRect.sizeDelta = new Vector2(0, 120);
            var choiceView = choiceTemplateButton.gameObject.AddComponent<ChoiceButtonView>();
            choiceView.label = choiceTemplateButton.GetComponentInChildren<TMP_Text>();
            choiceTemplateButton.gameObject.SetActive(false);

            var dialogueView = dialogueRoot.AddComponent<DialogueView>();
            dialogueView.background = background;
            dialogueView.characterImage = characterImage;
            dialogueView.nameText = nameText;
            dialogueView.bodyText = bodyText;
            dialogueView.tapHint = tapHint.gameObject;
            dialogueView.choiceContainer = chRect;
            dialogueView.choiceTemplate = choiceView;

            // --- 캐릭터 선택 화면
            var selectPanel = CreateImage(canvas.transform, "SelectPanel", new Color(0.10f, 0.10f, 0.13f, 0.97f));
            Stretch(selectPanel.rectTransform);

            var dayText = CreateText(selectPanel.transform, "DayText", "Day 1 / 7", 56, TextAlignmentOptions.Center);
            Anchor(dayText.rectTransform, new Vector2(0.5f, 0.88f), new Vector2(900, 100));

            var prompt = CreateText(selectPanel.transform, "Prompt", "오늘은 누구를 만날까?", 40, TextAlignmentOptions.Center);
            prompt.color = new Color(1, 1, 1, 0.6f);
            Anchor(prompt.rectTransform, new Vector2(0.5f, 0.81f), new Vector2(900, 80));

            var selectContainer = new GameObject("SelectContainer", typeof(RectTransform));
            selectContainer.transform.SetParent(selectPanel.transform, false);
            var sRect = selectContainer.GetComponent<RectTransform>();
            sRect.anchorMin = new Vector2(0.5f, 0.30f); sRect.anchorMax = new Vector2(0.5f, 0.76f);
            sRect.pivot = new Vector2(0.5f, 0.5f);
            sRect.sizeDelta = new Vector2(800, 0);
            sRect.anchoredPosition = Vector2.zero;
            var sLayout = selectContainer.AddComponent<VerticalLayoutGroup>();
            sLayout.spacing = 28;
            sLayout.childControlHeight = false;
            sLayout.childForceExpandHeight = false;
            sLayout.childControlWidth = true;
            sLayout.childAlignment = TextAnchor.MiddleCenter;

            var cardTemplate = CreateButton(selectContainer.transform, "CharacterCardTemplate", "이름", new Color(0.3f, 0.3f, 0.36f));
            cardTemplate.GetComponent<RectTransform>().sizeDelta = new Vector2(0, 220);
            cardTemplate.gameObject.SetActive(false);

            var restButton = CreateButton(selectPanel.transform, "RestButton", "오늘은 쉰다 (다음 날로)", new Color(0.22f, 0.22f, 0.27f));
            Anchor(restButton.GetComponent<RectTransform>(), new Vector2(0.5f, 0.16f), new Vector2(700, 110));

            var controller = canvas.gameObject.AddComponent<MainSceneController>();
            controller.selectPanel = selectPanel.gameObject;
            controller.dialoguePanelRoot = dialogueRoot;
            controller.dayText = dayText;
            controller.selectContainer = sRect;
            controller.characterCardTemplate = cardTemplate;
            controller.restButton = restButton;
            controller.dialogueView = dialogueView;

            // 대화 패널 탭 → 다음 대사
            UnityEditor.Events.UnityEventTools.AddPersistentListener(tapButton.onClick, controller.OnDialogueTap);

            SaveScene(scene, "Main");
        }

        static void BuildEndingScene()
        {
            var scene = NewScene();
            var canvas = CreateCanvas(out _);

            var bg = CreateImage(canvas.transform, "Background", new Color(0.07f, 0.07f, 0.09f));
            Stretch(bg.rectTransform);

            var portrait = CreateImage(canvas.transform, "CharacterImage", Color.white);
            portrait.preserveAspect = true;
            portrait.enabled = false;
            Anchor(portrait.rectTransform, new Vector2(0.5f, 0.70f), new Vector2(700, 900));

            var title = CreateText(canvas.transform, "TitleText", "Ending", 62, TextAlignmentOptions.Center);
            Anchor(title.rectTransform, new Vector2(0.5f, 0.38f), new Vector2(940, 110));

            var body = CreateText(canvas.transform, "BodyText", "", 40, TextAlignmentOptions.Top);
            Anchor(body.rectTransform, new Vector2(0.5f, 0.24f), new Vector2(900, 320));

            var restart = CreateButton(canvas.transform, "RestartButton", "처음부터 다시", new Color(0.85f, 0.45f, 0.5f));
            Anchor(restart.GetComponent<RectTransform>(), new Vector2(0.5f, 0.08f), new Vector2(700, 130));

            var view = canvas.gameObject.AddComponent<EndingView>();
            view.characterImage = portrait;
            view.titleText = title;
            view.bodyText = body;
            view.restartButton = restart;

            SaveScene(scene, "Ending");
        }

        // ------------------------------------------------------------ 헬퍼

        static Scene NewScene() =>
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        static void SaveScene(Scene scene, string name)
        {
            Directory.CreateDirectory(ScenePath);
            EditorSceneManager.SaveScene(scene, $"{ScenePath}/{name}.unity");
        }

        static Canvas CreateCanvas(out CanvasScaler scaler)
        {
            var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = Reference;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            if (Object.FindAnyObjectByType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            return canvas;
        }

        static Image CreateImage(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = color;
            return image;
        }

        static TextMeshProUGUI CreateText(Transform parent, string name, string text, float size, TextAlignmentOptions align)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.alignment = align;
            tmp.color = Color.white;
            if (Font != null) tmp.font = Font;
            tmp.raycastTarget = false;
            return tmp;
        }

        static Button CreateButton(Transform parent, string name, string label, Color color)
        {
            var image = CreateImage(parent, name, color);
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;

            var text = CreateText(image.transform, "Label", label, 40, TextAlignmentOptions.Center);
            Stretch(text.rectTransform, 24);
            return button;
        }

        static TMP_InputField CreateInputField(Transform parent, string name, string placeholder)
        {
            var image = CreateImage(parent, name, new Color(1, 1, 1, 0.10f));
            var field = image.gameObject.AddComponent<TMP_InputField>();

            var area = new GameObject("TextArea", typeof(RectTransform), typeof(RectMask2D));
            area.transform.SetParent(image.transform, false);
            Stretch(area.GetComponent<RectTransform>(), 24);

            var placeholderText = CreateText(area.transform, "Placeholder", placeholder, 38, TextAlignmentOptions.Left);
            placeholderText.color = new Color(1, 1, 1, 0.35f);
            Stretch(placeholderText.rectTransform);

            var input = CreateText(area.transform, "Text", "", 38, TextAlignmentOptions.Left);
            Stretch(input.rectTransform);

            field.textViewport = area.GetComponent<RectTransform>();
            field.textComponent = input;
            field.placeholder = placeholderText;
            field.targetGraphic = image;
            field.characterLimit = 8;
            return field;
        }

        static void Stretch(RectTransform rect, float padding = 0)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(padding, padding);
            rect.offsetMax = new Vector2(-padding, -padding);
        }

        static void Anchor(RectTransform rect, Vector2 anchor, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = Vector2.zero;
        }

        static void RegisterScenes()
        {
            string[] order = { "Boot", "Title", "Prologue", "Main", "Ending" };
            var list = new List<EditorBuildSettingsScene>();
            foreach (var name in order)
                list.Add(new EditorBuildSettingsScene($"{ScenePath}/{name}.unity", true));
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
