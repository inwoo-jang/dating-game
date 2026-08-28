using DatingSim.Character;
using DatingSim.Core;
using DatingSim.Save;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DatingSim.UI
{
    /// <summary>7일이 끝난 뒤의 엔딩 화면. 캐릭터 × (Normal / Romance) 조합.</summary>
    public class EndingView : MonoBehaviour
    {
        public Image characterImage;
        public TMP_Text titleText;
        public TMP_Text bodyText;
        public Button restartButton;

        void Start()
        {
            var gm = GameManager.Instance;
            if (restartButton != null)
            {
                restartButton.onClick.AddListener(() =>
                {
                    SaveManager.Delete();
                    gm.GoToTitle();
                });
            }
            if (gm == null) return;

            string id = gm.EndingCharacterId ?? gm.ResolveEndingCharacter();
            var data = gm.GetData(id);
            var state = gm.State.GetCharacter(id);

            // 두 갈래의 로맨스: 쌓아 올린 신뢰냐, 끌어당긴 분위기냐.
            bool trusted   = state.trust >= GameConfig.RomanceEndingTrust;
            bool chemistry = state.attraction >= GameConfig.RomanceEndingAttraction;
            bool romance   = state.affection >= GameConfig.RomanceEndingAffection && (trusted || chemistry);

            if (characterImage != null && data != null)
            {
                var sprite = data.GetExpression(romance ? (chemistry ? "close" : "smile") : "neutral");
                characterImage.sprite = sprite;
                characterImage.enabled = sprite != null;
            }

            string who = data != null ? data.displayName : "그";
            if (titleText != null)
            {
                if (!romance) titleText.text = $"{who} — Normal Ending";
                else if (chemistry && !trusted) titleText.text = $"{who} — Romance Ending: 끌림";
                else if (trusted && !chemistry) titleText.text = $"{who} — Romance Ending: 신뢰";
                else titleText.text = $"{who} — True Ending";
            }

            if (bodyText != null)
            {
                if (!romance)
                    bodyText.text = $"7일이 지났다.\n{who}와는 딱 그만큼의 거리로 남았다.\n\n\"조심히 가요.\"";
                else if (chemistry && !trusted)
                    bodyText.text = $"7일이 지났다.\n{who}는 아직 당신을 다 알지 못한다.\n그런데도 자꾸 먼저 연락이 온다.\n\n\"오늘도 늦게까지 있을 거예요?\"";
                else if (trusted && !chemistry)
                    bodyText.text = $"7일이 지났다.\n{who}는 당신 앞에서만 말이 길어진다.\n\n\"다음 주에도 볼 거죠?\"";
                else
                    bodyText.text = $"7일이 지났다.\n{who}는 이제 당신에게만 다르게 말하고,\n당신을 볼 때 다른 표정을 짓는다.\n\n\"이제 소개팅이라고 하지 말아요.\"";
            }
        }
    }
}
