using Client.RemoteConfig;
using Severex.RemoteConfig;
using TMPro;
using Tools.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI
{
    public class LeaderboardItemView : MonoBehaviour
    {
        [SerializeField] private GameObject _selector;
        [SerializeField] private Image _selectorIcon;
        [SerializeField] private Color _defaultColor;
        [SerializeField] private TextMeshProUGUI _position;
        [SerializeField] private TextMeshProUGUI _userName;
        [SerializeField] private TextMeshProUGUI _userPoints;
        
        [SerializeField] private ASwitcher _textsSwitcher;
        [SerializeField] private ASwitcher _scoreIconSwitcher;

        public void Initialize(int position, string userName, int userPoints)
        {
            _position.text = position.ToString();
            _userName.text = userName;
            _userPoints.text = userPoints.ToCurrencyString();
        }

        public void Select(bool active)
        {
            _textsSwitcher.SetState(active);
            _scoreIconSwitcher.SetState(active);
            _selector.SetActive(active);
            _selectorIcon.color = _defaultColor;
        }

        public void Dispose()
        {
            Select(false);
            _position.text = _userName.text = _userPoints.text = string.Empty;
        }
    }
}