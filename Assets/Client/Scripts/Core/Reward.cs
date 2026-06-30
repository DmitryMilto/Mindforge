using System;
using System.Collections.Generic;
using Client.RemoteConfig;
using Newtonsoft.Json;
using Severex.RemoteConfig;
using Severex.Tools.Extensions;
using Random = UnityEngine.Random;

namespace Client.Core
{
    [Serializable]
    public class Reward
    {
        [JsonProperty("t")] public CurrencyType CurrencyType { get; }
        [JsonProperty("c")] public int Count { get; }

        public Reward(CurrencyType currencyType, int count)
        {
            CurrencyType = currencyType;
            Count = count;
        }

        public static Reward[] GetRandomRewards(int receivedRewardsCount)
        {
            var rules = AppData.GameRewardsRules;
            
            
            var rewardRules = receivedRewardsCount >= RemoteConfigManager<RemoteKey>.GetInt(RemoteKey.game_count_last_reward)
                ? rules.GetRandom(new List<RandomRules[]>()
                {
                    rules[^1]
                })
                : rules[^1];

            var result = new Reward[rewardRules.Length];
            for (var i = 0; i < rewardRules.Length; i++)
            {
                var rule = rewardRules[i];
                result[i] = new Reward(rule.CurrencyType, Random.Range(rule.MinValue, rule.MaxValue));
            }

            return result;
        }

        public class RandomRules
        {
            public CurrencyType CurrencyType { get; }
            public int MinValue { get; }
            public int MaxValue { get; }

            public RandomRules(CurrencyType currencyType, int minValue, int maxValue)
            {
                CurrencyType = currencyType;
                MinValue = minValue;
                MaxValue = maxValue;
            }
        }
    }
}