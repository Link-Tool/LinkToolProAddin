namespace LinkToolAddin.host.mcp
{
    using System;
    using System.Collections.Generic;

    using System.Globalization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public partial class McpToolDefinition
    {
        [JsonProperty("tool")]
        public Tool Tool { get; set; }
    }

    public partial class Tool
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("arguments")]
        public string Arguments { get; set; }
    }
}