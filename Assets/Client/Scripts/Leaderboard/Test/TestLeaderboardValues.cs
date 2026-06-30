using System;
using System.Collections.Generic;
using System.Linq;
using Severex.Tools;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Client.Test
{
    public class TestLeaderboardValues : MonoBehaviour
    {
        private int _allUsersCount = 20;
        private int _minByLevel = 5;
        private int _maxByLevel = 50;
        private float _tryCount = 10000f;
        private int _botsPlayingNowCount = 11;
        
        [SerializeField] private float newUserGameMinRange = 2f; 
        [SerializeField] private float newUserGameMaxRange = 3f; 

        private Vector2 GetRange(int awayMinutes)
        {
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

        private int GetAwayHours()
        {
            switch (Random.Range(0, 100))
            {
                case <= 40:
                    return 22;
                case > 40 and <= 60:
                    return 20;
                case > 60 and <= 70:
                    return 12;
                case > 70 and <= 80:
                    return 8;
                case > 80 and <= 90:
                    return 3;
                case > 90 and <= 95:
                    return 1;
                default:
                    return 0;
            }
        }
        
        [ContextMenu("Test New user")]
        public void TestNewUser()
        {
            var minRange = 1;
            var maxRange = 10;

            var dic = new Dictionary<int, int>();
            var dicByDays = new List<Dictionary<int, int>>()
            {
                new Dictionary<int, int>(),
                new Dictionary<int, int>(),
                new Dictionary<int, int>(),
                new Dictionary<int, int>(),
                new Dictionary<int, int>(),
                new Dictionary<int, int>(),
                new Dictionary<int, int>(),
            };

            for (var tryIndex = 0; tryIndex < _tryCount; tryIndex++)
            {
                var userPoints = 0;
                
                var allPoints = new List<int>(_allUsersCount);
                allPoints.Add(0);
                allPoints.Add(0);

                for (var i = 3; i < _allUsersCount; i++)
                {
                    allPoints.Add((int) MathF.Round(Random.Range(_minByLevel, _maxByLevel) * Random.Range(minRange, maxRange)));
                }
                
                allPoints.Sort();
                allPoints.Reverse();

                for (var i = 0; i < 7; i++) // 7 days
                {
                    var botsWhoPlayNow = GetRandomBotsIdsWhoPlayNow(allPoints.Count, _botsPlayingNowCount);
                    for (var j = 0; j < 10; j++) // 10 games per day
                    {
                        if (j == 5) // Change bots every 5 games
                        {
                            botsWhoPlayNow = GetRandomBotsIdsWhoPlayNow(allPoints.Count, _botsPlayingNowCount);
                        }
                        
                        var pointsByLevel = 0;
                        for (var k = 0; k < 5; k++) // 5 question on level
                        {
                            pointsByLevel += Random.Range(0, 11) > 7 ? 1 : 5;
                            pointsByLevel += Random.Range(0, 11) > 9 ? 5 : 0;
                        }
                        
                        userPoints += pointsByLevel;

                        for (var k = 0; k < allPoints.Count; k++)
                        {
                            if (i == 0 && j == 0 && allPoints[k] == 0) continue; // Don't take points to zero points users after first game
                            
                            if (!botsWhoPlayNow.Contains(k)) continue; // Bot not playing this level
                            
                            if(!IsBotPlayingThisGame()) continue; // Bot not playing this game

                            var botPoints = (int) MathF.Round(pointsByLevel * Random.Range(newUserGameMinRange, newUserGameMaxRange));

                            if (i == 0 && k > allPoints.Count - 7) // Last 5 bots take only 50% of score at first day
                            {
                                botPoints = (int) MathF.Round(botPoints * 0.3f);
                                
                                if (botPoints < _minByLevel) continue; // Take nothing if bot points < min points by level
                            }

                            allPoints[k] += botPoints;
                        }
                    }
                    
                    // offline
                    var randomAwayMinutes = GetAwayHours() * 60;
                    var randomRange = GetRange(randomAwayMinutes);
                    for (int k = 0; k < allPoints.Count; k++)
                    {
                        var pointsToAdd = (int) MathF.Round(Random.Range(_minByLevel, _maxByLevel) * Random.Range(randomRange.x, randomRange.y));

                        // if (i == 0 && k > allPoints.Count - 7)
                        // {
                        //     pointsToAdd = (int) MathF.Round(pointsToAdd * 0.2f);
                        //     
                        //     if (pointsToAdd < _minByLevel) continue;
                        // }
                        
                        allPoints[k] += pointsToAdd;
                    }

                    // by days
                    var tempAllPoints = new List<int>();
                    tempAllPoints.AddRange(allPoints);
                    tempAllPoints.Add(userPoints);
                    tempAllPoints.Sort();
                    tempAllPoints.Reverse();

                    var userPlaceByDay = tempAllPoints.IndexOf(userPoints);
                    if (!dicByDays[i].ContainsKey(userPlaceByDay))
                    {
                        dicByDays[i].Add(userPlaceByDay, 1);
                    }
                    else
                    {
                        dicByDays[i][userPlaceByDay]++;
                    }
                    
                    tempAllPoints.Clear();
                }

                allPoints.Add(userPoints);

                allPoints.Sort();
                allPoints.Reverse();

                var userPlace = allPoints.IndexOf(userPoints);
                if (!dic.ContainsKey(userPlace))
                {
                    dic.Add(userPlace, 1);
                }
                else
                {
                    dic[userPlace]++;
                }
            }
            
            // var s = "Place : Probability\n";
            // foreach (var pair in dic.OrderByDescending(pair => pair.Value))
            // {
            //     s += $"{pair.Key + 1} = {pair.Value / _tryCount * 100}%\n";
            // }
            //
            // DDebug.Log($"Result: \n{s}");

            var sByDay = "";
            for (var i = 0; i < dicByDays.Count; i++)
            {
                sByDay += $"Day: {i + 1}\n\n";
                sByDay += "Place : Probability\n";
                foreach (var pair in dicByDays[i].OrderByDescending(pair => pair.Value))
                {
                    sByDay += $"{pair.Key + 1} = {pair.Value / _tryCount * 100}%\n";
                }

                sByDay += "\n";
            }

            DDebug.Log($"Result by days: \n{sByDay}");
        }
        
        [Space]
        [SerializeField] private float oldUserGameMinRange = 0.6f; 
        [SerializeField] private float oldUserGameMaxRange = 2f; 
        
        [ContextMenu("Test Old user")]
        public void TestOldUser()
        {
            var minRange = -4f;
            var maxRange = 10f;

            var dic = new Dictionary<int, int>();
            var startPositionDic = new Dictionary<int, int>();
            var dicByDays = new List<Dictionary<int, int>>()
            {
                new Dictionary<int, int>(),
                new Dictionary<int, int>(),
                new Dictionary<int, int>(),
                new Dictionary<int, int>(),
                new Dictionary<int, int>(),
                new Dictionary<int, int>(),
                new Dictionary<int, int>(),
            };

            for (var tryIndex = 0; tryIndex < _tryCount; tryIndex++)
            {
                var userPoints = Random.Range(100, 9999);
                
                var allPoints = new List<int>(_allUsersCount);

                for (var i = 1; i < _allUsersCount; i++)
                {
                    allPoints.Add((int) MathF.Round(userPoints + Random.Range(_minByLevel, _maxByLevel) * Random.Range(minRange, maxRange)));
                }
                
                var allPointsWithUser = new List<int>();
                allPointsWithUser.AddRange(allPoints);
                allPointsWithUser.Add(userPoints);
                
                allPointsWithUser.Sort();
                allPointsWithUser.Reverse();
                
                var startUserPlace = allPointsWithUser.IndexOf(userPoints);
                if (!startPositionDic.ContainsKey(startUserPlace))
                {
                    startPositionDic.Add(startUserPlace, 1);
                }
                else
                {
                    startPositionDic[startUserPlace]++;
                }
                
                allPointsWithUser.Clear();

                for (var i = 0; i < 7; i++) // 7 days
                {
                    var botsWhoPlayNow = GetRandomBotsIdsWhoPlayNow(allPoints.Count, _botsPlayingNowCount);
                    for (var j = 0; j < 10; j++) // 10 games per day
                    {
                        if (j == 5) // Change bots every 5 games
                        {
                            botsWhoPlayNow = GetRandomBotsIdsWhoPlayNow(allPoints.Count, _botsPlayingNowCount);
                        }
                        var pointsByLevel = 0;
                        for (var k = 0; k < 5; k++) // 5 question on level
                        {
                            pointsByLevel += Random.Range(0, 11) > 7 ? 1 : 5;
                            pointsByLevel += Random.Range(0, 11) > 9 ? 5 : 0;
                        }
                        userPoints += pointsByLevel;

                        for (int k = 0; k < allPoints.Count; k++)
                        {
                            if (!botsWhoPlayNow.Contains(k)) continue; // Bot not playing this level
                            
                            if(!IsBotPlayingThisGame()) continue; // Bot not playing this game
                            
                            allPoints[k] += (int) MathF.Round(pointsByLevel * Random.Range(oldUserGameMinRange, oldUserGameMaxRange));
                        }
                    }
                    
                    var randomAwayMinutes = GetAwayHours() * 60;
                    var randomRange = GetRange(randomAwayMinutes);
                    for (int k = 0; k < allPoints.Count; k++)
                    {
                        var pointsToAdd = (int) MathF.Round(Random.Range(_minByLevel, _maxByLevel) * Random.Range(randomRange.x, randomRange.y));
                        allPoints[k] += pointsToAdd;
                    }
                    
                    // by days
                    var tempAllPoints = new List<int>();
                    tempAllPoints.AddRange(allPoints);
                    tempAllPoints.Add(userPoints);
                    tempAllPoints.Sort();
                    tempAllPoints.Reverse();

                    var userPlaceByDay = tempAllPoints.IndexOf(userPoints);
                    if (!dicByDays[i].ContainsKey(userPlaceByDay))
                    {
                        dicByDays[i].Add(userPlaceByDay, 1);
                    }
                    else
                    {
                        dicByDays[i][userPlaceByDay]++;
                    }
                    
                    tempAllPoints.Clear();
                }

                allPoints.Add(userPoints);

                allPoints.Sort();
                allPoints.Reverse();

                var userPlace = allPoints.IndexOf(userPoints);
                if (!dic.ContainsKey(userPlace))
                {
                    dic.Add(userPlace, 1);
                }
                else
                {
                    dic[userPlace]++;
                }
            }
            
            var startS = "Start Place : Count\n";
            foreach (var pair in startPositionDic.OrderByDescending(pair => pair.Value))
            {
                startS += $"{pair.Key + 1} = {pair.Value / _tryCount * 100}%\n";
            }
            
            DDebug.Log($"Result: \n{startS}");
            
            // var s = "Place : Count\n";
            // foreach (var pair in dic.OrderByDescending(pair => pair.Value))
            // {
            //     s += $"{pair.Key + 1} = {pair.Value / _tryCount * 100}%\n";
            // }
            //
            // DDebug.Log($"Result: \n{s}");
            
            var sByDay = "";
            for (var i = 0; i < dicByDays.Count; i++)
            {
                sByDay += $"Day: {i + 1}\n\n";
                sByDay += "Place : Probability\n";
                foreach (var pair in dicByDays[i].OrderByDescending(pair => pair.Value))
                {
                    sByDay += $"{pair.Key + 1} = {pair.Value / _tryCount * 100}%\n";
                }

                sByDay += "\n";
            }

            DDebug.Log($"Result by days: \n{sByDay}");
        }

        private List<int> GetRandomBotsIdsWhoPlayNow(int allBotsCount, int needBotsCount)
        {
            var result = new List<int>(needBotsCount);

            while (result.Count < needBotsCount)
            {
                var randomId = Random.Range(0, allBotsCount);

                if (result.Contains(randomId)) continue;

                result.Add(randomId);
            }
            
            return result;
        }

        private bool IsBotPlayingThisGame()
        {
            return Random.Range(0, 100) < 40; // 40% bots playing now
        }
    }
}