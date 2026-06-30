using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Severex.Tools.Extensions;
using UnityEngine;

namespace Client.Data
{
    [Serializable]
    public class CategoryInfo
    {
        [JsonIgnore] public string Key => _key;
        [JsonIgnore] public string Name => _name;
        [JsonIgnore] public bool IsPremium => _isPremium;
        [JsonIgnore] public string ColorHEX => _colorHEX;

        #region Serializable Properties

        [JsonProperty("key")] [SerializeField] private string _key;
        [JsonProperty("name")] [SerializeField] private string _name;
        [JsonProperty("premium")] [SerializeField] private bool _isPremium;
        [JsonProperty("color")] [SerializeField] private string _colorHEX;
        
        [JsonProperty("opened")] public int OpenedFrom { get; private set; }
        
        [JsonProperty("min_level", NullValueHandling = NullValueHandling.Ignore)] 
        public int? MinLevel { get; set; }

#if RT_DEV
        [JsonProperty("questions", NullValueHandling = NullValueHandling.Ignore)]
        public Dictionary<string, QuestionInfo> Questions { get; protected set; }
#endif

        #endregion

        [JsonIgnore]
        public Color Color
        {
            get
            {
                _cachedColor ??= string.IsNullOrEmpty(ColorHEX) ? Color.white : ColorHEX.ToColor();
                return _cachedColor.Value;
            }
        }

        [JsonIgnore] private Color? _cachedColor;
    }
}