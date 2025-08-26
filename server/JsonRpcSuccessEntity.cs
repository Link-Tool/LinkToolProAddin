namespace LinkToolAddin.server
{
    using Newtonsoft.Json;

    public partial class JsonRpcSuccessEntity : JsonRpcResultEntity
    {
        [JsonProperty("jsonrpc")]
        public string Jsonrpc { get; set; }

        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("id")]
        public long Id { get; set; }
    }
}