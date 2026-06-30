using System;
using System.Collections.Generic;
using System.Linq;
using Client.Data;
using Newtonsoft.Json;

namespace Client.Core
{
    [Serializable]
    public class CurrentLevelProgress
    {
        [JsonProperty("qs")] public QuestionInfo[] Questions { get; set; }
        [JsonProperty("c")] public string Category { get; set; }
        [JsonProperty("type")] public bool IsPremium { get; set; }
        [JsonProperty("r")] public Reward[] Reward { get; set; }
        [JsonProperty("hw")] public string[] HideWords { get; set; }
        [JsonProperty("rc")] public Dictionary<string, int> RightAnswerChance { get; set; }
        
        [JsonProperty("as")] public bool[] Answers { get; set; }
        [JsonProperty("q")] public int QuestionId { get; set; }
        [JsonProperty("p")] public int Points { get; set; }
        [JsonProperty("t")] public int Timer { get; set; }
        [JsonProperty("is")] public bool[] IsStarted { get; set; }
    }
    
}