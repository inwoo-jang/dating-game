using System;
using DatingSim.Dialogue;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DatingSim.UI
{
    /// <summary>선택지 버튼 1개. ChoiceContainer 안에서 복제되어 쓰인다.</summary>
    [RequireComponent(typeof(Button))]
    public class ChoiceButtonView : MonoBehaviour
    {
        public TMP_Text label;

        Button _button;
        DialogueChoice _choice;
        Action<DialogueChoice> _onClick;

        void Awake()
        {
            _button = GetComponent<Button>();
            _button.onClick.AddListener(() => _onClick?.Invoke(_choice));
        }

        public void Bind(DialogueChoice choice, Action<DialogueChoice> onClick)
        {
            _choice = choice;
            _onClick = onClick;
            if (label != null) label.text = choice != null ? choice.text : string.Empty;
        }
    }
}
