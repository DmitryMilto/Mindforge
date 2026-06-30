using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Scripts.Tutorial
{
    public class TutorialBoosterView : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private Image _icon;
        [SerializeField] private TextMeshProUGUI _title;

        [SerializeField] private Color _activeColor;
        [SerializeField] private Color _inactiveColor;

        public enum BoosterState
        {
            Active,
            Inactive
        }

        public Button Button => _button;
        
        public void SetState(BoosterState state)
        {
            switch (state)
            {
                case BoosterState.Active:
                    _icon.color = _activeColor;
                    _title.color = _activeColor;
                    break;
                case BoosterState.Inactive:
                    _icon.color = _inactiveColor;
                    _title.color = _inactiveColor;
                    break;
            }
        }
    }
}