using System;
using System.Collections.Generic;
using Client.Leaderboard;

namespace Client.Tutorial
{
    public class TutorialLeaderboardInfo : LeaderboardInfo
    {
        public TutorialLeaderboardInfo(DateTime startDateTime, List<UserInfo> userInfos, int leagueId) : base(startDateTime, userInfos, leagueId) { }

        public void SetLeagueId(int newValue)
        {
            _leagueId = newValue;
        }
    }
}