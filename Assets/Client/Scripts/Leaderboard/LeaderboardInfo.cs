using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Client.Leaderboard
{
    [Serializable]
    public class LeaderboardInfo
    {
        [JsonProperty("s_dt")] protected DateTime _startDateTime;
        [JsonProperty("us_i")] protected List<UserInfo> _userInfos;
        [JsonProperty("l_id")] protected int _leagueId;

        [JsonIgnore] public DateTime StartDateTime => _startDateTime;
        [JsonIgnore] public List<UserInfo> UserInfos => _userInfos;
        [JsonIgnore] public int LeagueId
        {
            get
            {
                // HACK to old users
                if (_leagueId >= GameConstants.GameColors.Leagues.Length)
                {
                    _leagueId = GameConstants.GameColors.Leagues.Length - 1;
                }
                return _leagueId;
            }
        }

        public LeaderboardInfo(DateTime startDateTime, List<UserInfo> userInfos, int leagueId)
        {
            _startDateTime = startDateTime;
            _userInfos = userInfos;
            _leagueId = leagueId;
        }
        
        
        [Serializable]
        public class UserInfo
        {
            [JsonProperty("nn")] public string NickName { get; private set; }
            [JsonProperty("p")] public int IsPlayer { get; private set; }
            [JsonProperty("s")] public int Score { get; set; }

            public UserInfo(string nickName, int score, int isPlayer)
            {
                NickName = nickName;
                IsPlayer = isPlayer;
                Score = score;
            }

            public void ChangeNickName(string newNickName)
            {
                NickName = newNickName;
            }
        }
    }
}