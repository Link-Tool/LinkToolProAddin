using Newtonsoft.Json;

namespace LinkToolAddin.host.prompt;

public class UserPrompt
{
    [JsonProperty("name")]
    public string Name { get; set; }
    [JsonProperty("description")]
    public string Description { get; set; }
    [JsonProperty("arguments")]
    public string Arguments { get; set; }
}