using UnityEngine;
using UnityEngine.UI;
namespace Strikora.Gameplay
{
    /// <summary>Optional Unity UI bridge for the 10/15/30 minute pre-match choices.</summary>
    public sealed class MatchDurationMenu : MonoBehaviour
    {
        [SerializeField] private Button tenMinuteButton;
        [SerializeField] private Button fifteenMinuteButton;
        [SerializeField] private Button thirtyMinuteButton;
        [SerializeField] private Text tenMinuteLabel;
        [SerializeField] private Text fifteenMinuteLabel;
        [SerializeField] private Text thirtyMinuteLabel;
        [SerializeField] private Color selectedColor = Color.white;
        [SerializeField] private Color normalColor = Color.gray;
        private void OnEnable()
        {
            if (tenMinuteButton != null) tenMinuteButton.onClick.AddListener(Select10);
            if (fifteenMinuteButton != null) fifteenMinuteButton.onClick.AddListener(Select15);
            if (thirtyMinuteButton != null) thirtyMinuteButton.onClick.AddListener(Select30);
            Refresh();
        }
        private void OnDisable()
        {
            if (tenMinuteButton != null) tenMinuteButton.onClick.RemoveListener(Select10);
            if (fifteenMinuteButton != null) fifteenMinuteButton.onClick.RemoveListener(Select15);
            if (thirtyMinuteButton != null) thirtyMinuteButton.onClick.RemoveListener(Select30);
        }
        public void Select10() { if (MatchDurationSettings.Select(10)) Refresh(); }
        public void Select15() { if (MatchDurationSettings.Select(15)) Refresh(); }
        public void Select30() { if (MatchDurationSettings.Select(30)) Refresh(); }
        private void Refresh()
        {
            int selected = MatchDurationSettings.SelectedMinutes;
            SetButton(tenMinuteButton, tenMinuteLabel, selected == 10);
            SetButton(fifteenMinuteButton, fifteenMinuteLabel, selected == 15);
            SetButton(thirtyMinuteButton, thirtyMinuteLabel, selected == 30);
        }
        private void SetButton(Button button, Text label, bool selected)
        {
            if (button != null) button.interactable = !selected;
            if (label != null) label.color = selected ? selectedColor : normalColor;
        }
    }
}