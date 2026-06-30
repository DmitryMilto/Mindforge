using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Client.Data
{
    [Serializable]
    public class ServersInfo
    {
        [JsonProperty("servers", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Servers = new List<string>();
    }
}