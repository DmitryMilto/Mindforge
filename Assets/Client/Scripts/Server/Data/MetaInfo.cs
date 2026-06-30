using Newtonsoft.Json;

namespace Client.Data
{
    public class MetaInfo
    {
        [JsonProperty("lastupdate")] public long LastUpdate { get; set; }
    }
}