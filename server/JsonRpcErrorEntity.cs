namespace LinkToolAddin.server
{
    using Newtonsoft.Json;

    public partial class JsonRpcErrorEntity : JsonRpcResultEntity
    {
        [JsonProperty("jsonrpc")]
        public string Jsonrpc { get; set; } = "2.0";

        [JsonProperty("error")]
        public Error Error { get; set; }

        [JsonProperty("id")]
        public long Id { get; set; }
    }

    public partial class Error
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}