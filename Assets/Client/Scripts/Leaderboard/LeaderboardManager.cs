using System;
using System.Collections.Generic;
using System.IO;
using Client.RemoteConfig;
using Severex.RemoteConfig;
using Severex.Session;
using Severex.Tools;
using Severex.Tools.Extensions;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Random = UnityEngine.Random;

namespace Client.Leaderboard
{
    public class LeaderboardManager : IInitializable
    {
        [Inject] public  AppData _appData;
        [Inject] public  ShopContainer _shopContainer;

        public static LeaderboardManager Instance { get; private set; }
        public static bool IsReady { get; private set; }

        private LeaderboardInfo _leaderboardInfo;

        private LeaderboardInfo _previousLeaderboardInfo;

        public LeaderboardInfo LeaderboardInfo => _leaderboardInfo;
        public LeaderboardInfo PreviousInfo => _previousLeaderboardInfo;

        private DateTime _lastUnfocusDateTime
        {
            get => PlayerPrefsExtensions.GetDate(GameConstants.PlayerPrefsKeys.LastUnfocus, DateTime.MaxValue);
            set
            {
                PlayerPrefsExtensions.SetDate(GameConstants.PlayerPrefsKeys.LastUnfocus, value);
                PlayerPrefs.Save();
            }
        }


        public bool IsNeedShowLeaderboardResultWindow;
        
        private const int AllUsersCount = 20;
        private const int MINByLevel = 5;
        private const int MAXByLevel = 50;
        private const int MAXBotsPlayingNowCount = 11;
        private const float AdditionalPointsMinRange = 2f;
        private const float AdditionalPointsMaxRange = 3f;

        private List<LeaderboardInfo.UserInfo> _allUsersPlayingNow;
        private bool _isFirstDay;

        public void Initialize()
        {
            DDebug.Log("[Leaderboard Manager] Initialize");
            
            ApplicationPauseExecute.OnApplicationPauseEvent += OnApplicationPause;
            ApplicationPauseExecute.OnApplicationUnpauseEvent += OnApplicationUnpause;
            
            Instance ??= this;

            LoadLeaderboardAsync(ReInitialize);
        }

        private void ReInitialize(LeaderboardInfo info)
        {
            DDebug.Log($"[{this}] : ReInitialize ");
            AddedOfflinePoints();
            
            var now = DateTime.Now;
            if (info == null || info.StartDateTime.AddDays(7) < now || info.StartDateTime > now)
            {
                _previousLeaderboardInfo = info;
                _leaderboardInfo = GenerateLeaderboard();
                _appData.SaveLeaderboard(_leaderboardInfo);
                if(_previousLeaderboardInfo != null)IsNeedShowLeaderboardResultWindow = true;
            }
            else
            {
                IsNeedShowLeaderboardResultWindow = false;
                _leaderboardInfo = info;
            }

            UpdatePlayingNowUsersList();

            var startDateTime = _leaderboardInfo.StartDateTime;
            var today = DateTime.Today;

            _isFirstDay = startDateTime.Day == today.Day && startDateTime.Month == today.Month &&
                          startDateTime.Year == today.Year;

            IsReady = true;
        }
        
        private void OnApplicationUnpause()
        {
            ReInitialize(_leaderboardInfo);
        }

        private void OnApplicationPause()
        {
            _lastUnfocusDateTime = DateTime.Now;
        }

        private void LoadLeaderboardAsync(Action<LeaderboardInfo> onComplete)
        {
            _appData.LoadLeaderboard(onComplete);
        }

        private LeaderboardInfo GenerateLeaderboard()
        {
            return new LeaderboardInfo(DateTime.Today,
                _shopContainer.GetCurrencyCount(CurrencyType.Star) < 1 ? GenerateBotsForNewUser() : GenerateBotsForOldUser(),
                GetLeagueId());
        }

        private List<LeaderboardInfo.UserInfo> GenerateBotsForNewUser()
        {
            DDebug.Log($"[{this}] : GenerateBotsForNewUser");
            var minRange = 1;
            var maxRange = 10;

            var leaderboardNames = Resources.Load<LeaderboardNames>(Path.Combine("Configs", "LeaderboardNames"));

            var allPoints = new List<int>(AllUsersCount);
            allPoints.Add(0); // user points
            allPoints.Add(0);
            allPoints.Add(0);

            for (var i = allPoints.Count; i < AllUsersCount; i++)
            {
                allPoints.Add((int) MathF.Round(Random.Range(MINByLevel, MAXByLevel) * Random.Range(minRange, maxRange)));
            }

            if (string.IsNullOrEmpty(AppData.PlayerName))
            {
                AppData.PlayerName = "default_player_name".Translate();
                DDebug.Log($"[{this}] : GenerateBotsForNewUser : PlayerName={AppData.PlayerName}");
            }

            var allNames = new List<string>(AllUsersCount);
            allNames.Add(AppData.PlayerName); // user name

            for (var i = allNames.Count; i < AllUsersCount; i++)
            {
                allNames.Add(leaderboardNames.GetBotNames(AppData.CurrentLanguage).GetRandom(allNames));
            }

            var userInfos = new List<LeaderboardInfo.UserInfo>(AllUsersCount);

            for (var i = userInfos.Count; i < AllUsersCount; i++)
            {
                userInfos.Add(new LeaderboardInfo.UserInfo(allNames[i], allPoints[i], i == 0 ? 1 : 0));
            }

            Resources.UnloadAsset(leaderboardNames);

            return userInfos;
        }
        
        private List<LeaderboardInfo.UserInfo> GenerateBotsForOldUser()
        {
            DDebug.Log($"[{this}] : GenerateBotsForNewUser");
            var minRange = -4f;
            var maxRange = 10f;

            var leaderboardNames = Resources.Load<LeaderboardNames>(Path.Combine("Configs", "LeaderboardNames"));

            var allPoints = new List<int>(AllUsersCount);
            var userPoints = _shopContainer.GetCurrencyCount(CurrencyType.Star);
            allPoints.Add(userPoints); // user points

            for (var i = allPoints.Count; i < AllUsersCount; i++)
            {
                var points = (int) MathF.Round(userPoints + Random.Range(MINByLevel, MAXByLevel) * Random.Range(minRange, maxRange));
                allPoints.Add(points < 0 ? 0 : points);
            }

            var allNames = new List<string>(AllUsersCount);
            allNames.Add(AppData.PlayerName); // user name

            for (var i = allNames.Count; i < AllUsersCount; i++)
            {
                allNames.Add(leaderboardNames.GetBotNames(AppData.CurrentLanguage).GetRandom(allNames));
            }

            var userInfos = new List<LeaderboardInfo.UserInfo>(AllUsersCount);

            for (var i = userInfos.Count; i < AllUsersCount; i++)
            {
                userInfos.Add(new LeaderboardInfo.UserInfo(allNames[i], allPoints[i], i == 0 ? 1 : 0));
            }

            Resources.UnloadAsset(leaderboardNames);

            return userInfos;
        }

        public void AddPlayerPoints(int points)
        {
            _leaderboardInfo.UserInfos[0].Score += points;

            var playerLevel = AppData.PlayerLevel;
            
            var lastFiveUsers = new List<LeaderboardInfo.UserInfo>();
            lastFiveUsers.AddRange(_leaderboardInfo.UserInfos);
            lastFiveUsers.Remove(_leaderboardInfo.UserInfos[0]);
            lastFiveUsers.Sort(ComparisonByScoreAndPlayer);
            lastFiveUsers.RemoveRange(5, lastFiveUsers.Count - 5);

            for (var i = 1; i < _leaderboardInfo.UserInfos.Count; i++)
            {
                var user = _leaderboardInfo.UserInfos[i];
                if (_isFirstDay && playerLevel == 0 && user.Score == 0) continue; // Don't take points to zero points users after first game
                
                if (!_allUsersPlayingNow.Contains(user)) continue; // Bot not playing this level
                
                if(!IsBotPlayingThisGame()) continue; // Bot not playing this game
                
                var additionalPoints = (int) MathF.Round(points * Random.Range(AdditionalPointsMinRange, AdditionalPointsMaxRange));

                if (_isFirstDay && lastFiveUsers.Contains(user)) // Last 5 bots take only 50% of score at first day
                {
                    additionalPoints = (int) MathF.Round(additionalPoints * 0.5f);
                                
                    if (additionalPoints < MINByLevel) continue; // Take nothing if bot points < min points by level
                }

                _leaderboardInfo.UserInfos[i].Score += additionalPoints;
            }

            _appData.SaveLeaderboard(_leaderboardInfo);

            if (playerLevel % 5 == 0)
            {
                UpdatePlayingNowUsersList();
            }
        }

        private int ComparisonByScoreAndPlayer(LeaderboardInfo.UserInfo x, LeaderboardInfo.UserInfo y)
        {
            if (ReferenceEquals(null, x)) return -1;
            if (ReferenceEquals(null, y)) return 1;
            if (x.Score > y.Score) return 1;
            if (x.Score == y.Score) return x.IsPlayer.CompareTo(y.IsPlayer);
            if (x.Score < y.Score) return -1;
            return 0;
        }

        public void RenamePlayer(string newPlayerNickName)
        {
            DDebug.Log($"[{this}] : RenamePlayer : newPlayerNickName={newPlayerNickName}");
            _leaderboardInfo.UserInfos[0].ChangeNickName(newPlayerNickName);
            _appData.SaveLeaderboard(_leaderboardInfo);
        }

        private void UpdatePlayingNowUsersList()
        {
            _allUsersPlayingNow = GetRandomBotsIdsWhoPlayNow(AllUsersCount, MAXBotsPlayingNowCount);
        }

        private void AddedOfflinePoints()
        {
            if (_leaderboardInfo == null) return;
            
            var awayTotalMinutes = (int) (DateTime.Now - _lastUnfocusDateTime).TotalMinutes;

            if (awayTotalMinutes < 1) return;
            
            var range = GetOfflinePointsRange(awayTotalMinutes);
            
            if (range == Vector2.zero) return;
            
            for (var i = 0; i < _leaderboardInfo.UserInfos.Count; i++)
            {
                if (_leaderboardInfo.UserInfos[i].IsPlayer == 1) continue;
                
                var randomRange = Random.Range(range.x, range.y);
                var pointsToAdd = (int) MathF.Round(Random.Range(MINByLevel, MAXByLevel) * randomRange);
                _leaderboardInfo.UserInfos[i].Score += pointsToAdd;
            }
            
            _appData.SaveLeaderboard(_leaderboardInfo);
        }

        private Vector2 GetOfflinePointsRange(int awayMinutes)
        {
            // TODO: move to constants
            switch (awayMinutes)
            {
                case >= 30 and <= 60:
                    return new Vector2(0f, 1.1f);
                case > 60 and <= 180:
                    return new Vector2(0.5f, 1.5f);
                case > 180 and <= 360:
                    return new Vector2(1.5f, 2f);
                case > 360 and <= 720:
                    return new Vector2(2f, 2.5f);
                case > 720 and <= 1440:
                    return new Vector2(2.5f, 3f);
                case > 1440 and <= 2160:
                    return new Vector2(3f, 3.5f);
                case > 2160 and <= 2880:
                    return new Vector2(3.5f, 4.5f);
                case > 2880 and <= 4320:
                    return new Vector2(4.5f, 5f);
                case > 4320:
                    return new Vector2(5f, 10f);
                default: 
                    return Vector2.zero;
            }
        }

        private int GetLeagueId()
        {
            var leaguesScoreString = RemoteConfigManager<RemoteKey>.GetString(RemoteKey.leaderboard_leagues_points_new);
            var leaguesScoreSplitedString = leaguesScoreString.Split(',');
            var leaguesScore = new List<int>();
            foreach (var number in leaguesScoreSplitedString)
            {
                leaguesScore.Add(int.Parse(number));
            }
            var score = _shopContainer.GetCurrencyCount(CurrencyType.Star);
            
            if (score < leaguesScore[0]) return 0;
            
            var id = 0;
            foreach (var leagueScore in leaguesScore)
            {
                if (score >= leagueScore) id++;
                else break;
            }

            if (id >= leaguesScore.Count) id = leaguesScore.Count - 1;
            return id;
        }
        
        private List<LeaderboardInfo.UserInfo> GetRandomBotsIdsWhoPlayNow(int allUsersCount, int needBotsCount)
        {
            var result = new List<LeaderboardInfo.UserInfo>(needBotsCount);

            while (result.Count < needBotsCount)
            {
                var randomId = Random.Range(0, allUsersCount);
                var randomUser = _leaderboardInfo.UserInfos[randomId];
                
                if (result.Contains(randomUser) || randomUser.IsPlayer == 1) continue;

                result.Add(randomUser);
            }
            
            return result;
        }
        
        private bool IsBotPlayingThisGame()
        {
            return Random.Range(0, 100) < 40; // 40% bots playing now
        }
    }
}