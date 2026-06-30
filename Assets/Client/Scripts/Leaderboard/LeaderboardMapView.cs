using System.Collections.Generic;
using Client.RemoteConfig;
using Severex.RemoteConfig;
using Severex.Tools.Extensions;
using TMPro;
using Tools.Extensions;
using UnityEngine;

namespace Client.Leaderboard
{
    public class LeaderboardMapView : MonoBehaviour
    {
        [SerializeField] private LeaderboardSkillLevelView _skillLevelView;
        [SerializeField] private LeaderboardMapItemView[] _mapItems;
        [SerializeField] private TextMeshProUGUI _description;

        private const string LastValueTemplateKey = "leaderboard_map_more";
        private const string ValueTemplate = "{0} - {1}";
        private const string NotLastLeagueKey = "leaderboard_map_description_1";
        private const string LastLeagueKey = "leaderboard_map_description_2";
        
        public void Initialize(LeaderboardInfo leaderboardInfo)
        {
            _skillLevelView.Initialize(leaderboardInfo.LeagueId);

            var leaguesScoreString = RemoteConfigManager<RemoteKey>.GetString(RemoteKey.leaderboard_leagues_points_new);
            var leaguesScoreSplitedString = leaguesScoreString.Split(',');
            var leaguesScore = new List<int>();
            foreach (var number in leaguesScoreSplitedString)
            {
                leaguesScore.Add(int.Parse(number));
            }

            var scoreId = leaguesScore.Count - 1;
            for (var i = 0; i < leaguesScore.Count; i++)
            {
                var leagueName = string.Format(GameConstants.LeagueNameKeyTemplate, scoreId).Translate();
                if (i == 0)
                {
                    _mapItems[i].Initialize(leagueName,
                        string.Format(LastValueTemplateKey.Translate(), leaguesScore[scoreId - 1].ToCurrencyString()));
                }
                else if (i == leaguesScore.Count - 1)
                {
                    var value = string.Format(ValueTemplate, 0, (leaguesScore[scoreId] - 1).ToCurrencyString());
                    _mapItems[i].Initialize(leagueName, value);
                }
                else
                {
                    var value = string.Format(ValueTemplate, leaguesScore[scoreId - 1].ToCurrencyString(),
                        (leaguesScore[scoreId] - 1).ToCurrencyString());

                    _mapItems[i].Initialize(leagueName, value);
                }

                scoreId--;
            }

            _mapItems[leaguesScore.Count - 1 - leaderboardInfo.LeagueId].Select(true);

            var maxId = leaguesScore.Count - 1;
            
            _description.text = maxId == leaderboardInfo.LeagueId ? LastLeagueKey.Translate() : NotLastLeagueKey.Translate();
        }

        public void Dispose()
        {
            for (var i = 0; i < _mapItems.Length; i++)
            {
                _mapItems[i].Dispose();
            }
        }
    }
}