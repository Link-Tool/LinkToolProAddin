using Newtonsoft.Json;

namespace LinkToolAddin.server
{
    using Newtonsoft.Json;

    public partial class JsonRpcResultEntity
    {
        [JsonProperty("jsonrpc")]
        public string Jsonrpc { get; set; } = "2.0";

        [JsonProperty("id")]
        public long Id { get; set; }
    }
}