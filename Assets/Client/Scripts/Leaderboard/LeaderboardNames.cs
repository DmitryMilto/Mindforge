using System;
using System.Collections.Generic;
using Severex.Localizations;
using Severex.Tools;
using UnityEngine;

namespace Client.Leaderboard
{
    [CreateAssetMenu(fileName = "LeaderboardNames", menuName = "Client/LeaderboardNames")]
    public class LeaderboardNames : ScriptableObject
    {
        [SerializeField] private NicknamesDictionary _botNames;
        [SerializeField] private NicknamesDictionary _playerNames;

        public void SetBotNames(NicknamesDictionary newNames)
        {
            _botNames = newNames;
        }
        
        public void SetPlayerNames(NicknamesDictionary newNames)
        {
            _playerNames = newNames;
        }

        public List<string> GetBotNames(SystemLanguageSeverex language)
        {
            var botNames = !_botNames.ContainsKey(language)
                ? _botNames[SystemLanguageSeverex.English].nicknames
                : _botNames[language].nicknames;
            return botNames;
        }
        
        public List<string> GetPlayerNames(SystemLanguageSeverex language)
        {
            return !_playerNames.TryGetValue(language, out var playerName)
                ? _playerNames[SystemLanguageSeverex.English].nicknames
                : playerName.nicknames;
        }

        [Serializable]
        public class NicknameList
        {
            public List<string> nicknames = new List<string>();
        }
        
        [Serializable]
        public class NicknamesDictionary : SerializableDictionary<SystemLanguageSeverex, NicknameList> { }
    }
}