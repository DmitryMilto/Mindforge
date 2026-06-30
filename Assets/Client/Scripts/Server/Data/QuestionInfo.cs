using System;
using Newtonsoft.Json;
using UnityEngine;

namespace Client.Data
{
    [Serializable]
    public class QuestionInfo
    {
        [JsonIgnore] public string Key => _key;
        [JsonIgnore] public int Prior => _prior;
        [JsonIgnore] public string Question => _question;
        [JsonIgnore] public string Fact => _fact;
        [JsonIgnore] public string[] Wrong => _wrong;
        [JsonIgnore] public string Right => _right;
        [JsonIgnore] public string Image => _image;
        
        [JsonIgnore] public bool IsLooped
        {
            get => _isLooped;
            set => _isLooped = value;
        }
        
        [JsonIgnore] public string ColorHEX => _colorHEX;
        [JsonIgnore] public long LastUpdate => _lastUpdate;


        #region Serializable Properties

        [JsonProperty("key")] [SerializeField] private string _key;
        [JsonProperty("prior")] [SerializeField] private int _prior;
        [JsonProperty("question")] [SerializeField] private string _question;
        [JsonProperty("fact")] [SerializeField] private string _fact;
        [JsonProperty("wrong")] [SerializeField] private string[] _wrong;
        [JsonProperty("right")] [SerializeField] private string _right;
        [JsonProperty("isLooped")] [SerializeField] private bool _isLooped;
        [JsonProperty("img", NullValueHandling = NullValueHandling.Ignore)] [SerializeField] private string _image;
        [JsonProperty("color", NullValueHandling = NullValueHandling.Ignore)] private string _colorHEX;
        [JsonProperty("lastupdate")] private long _lastUpdate;
        
        
        #endregion
        
        
    }

    public class BattleQuestionInfo : QuestionInfo
    {
        [JsonIgnore] public string ColorHEX => _colorHEX;
        [JsonIgnore] public string CategoryId => _categoryId;
        
        
        [JsonProperty("categoryId")] private string _categoryId;
        [JsonProperty("color", NullValueHandling = NullValueHandling.Ignore)] private string _colorHEX;
        
    }


    public class QuestionMetaInfo
    {
        [JsonIgnore] public string Key => _id;
        [JsonIgnore] public long LastUpdate => _lastupdate;
        
        
        [JsonProperty("key")] private string _id;
        [JsonProperty("lastupdate")] private long _lastupdate;
    }
}