using Client.UI;
using TMPro;
using UnityEngine;

namespace Client.Leaderboard
{
    public class LeaderboardMapItemView : MonoBehaviour
    {
        [SerializeField] private GameObject _selector;
        [SerializeField] private GameObject _dotIdle;
        [SerializeField] private GameObject _dotSelected;
        [SerializeField] private TextMeshProUGUI _leagueName;
        [SerializeField] private TextMeshProUGUI _leaguePoints;
        
        [SerializeField] private ASwitcher _textsSwitcher;

        public void Initialize(string leagueName, string leaguePointsRange)
        {
            _leagueName.text = leagueName;
            _leaguePoints.text = leaguePointsRange;
        }

        public void Select(bool active)
        {
            _textsSwitcher.SetState(active);
            _selector.SetActive(active);
            _dotIdle.SetActive(!active);
            _dotSelected.SetActive(active);
        }

        public void Dispose()
        {
            Select(false);
            _leagueName.text = _leaguePoints.text = string.Empty;
        }
    }
}