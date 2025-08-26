using System.Collections.Generic;

namespace LinkToolAddin.host.prompt;

public class PromptRequest
{
    public PromptServer PromptServer { get; set; }
    public string PromptName { get; set; }
    public Dictionary<string, string> PromptArgs { get; set; }
}