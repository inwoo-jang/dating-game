using DatingSim.Core;
using DatingSim.Save;
using UnityEngine;
using UnityEngine.UI;

namespace DatingSim.UI
{
    /// <summary>타이틀 화면: 이름 입력 → New Game, 세이브가 있으면 Continue.</summary>
    public class TitleView : MonoBehaviour
    {
        public Button newGameButton;
        public Button continueButton;

        void Start()
        {
            if (continueButton != null)
            {
                continueButton.gameObject.SetActive(SaveManager.HasSave());
                continueButton.onClick.AddListener(OnContinue);
            }
            if (newGameButton != null) newGameButton.onClick.AddListener(OnNewGame);
        }

        void OnNewGame()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            gm.NewGame("나");
            gm.GoToPrologue();
        }

        void OnContinue()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            if (gm.LoadGame()) gm.GoToMain();
        }
    }
}
