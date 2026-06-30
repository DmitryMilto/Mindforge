using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Client.Data
{
    [Serializable]
    public class CategoriesInfo : MetaInfo
    {
        [JsonProperty("categories")] public Dictionary<string, CategoryInfo> Categories { get; set; }
    }
}