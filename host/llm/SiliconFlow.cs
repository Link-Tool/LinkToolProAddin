using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using LinkToolAddin.common;
using LinkToolAddin.host.llm.entity;
using LinkToolAddin.host.llm.entity.stream;
using Newtonsoft.Json;

namespace LinkToolAddin.host.llm;

public class SiliconFlow : Llm
{
    public string model { get; set; } = "Qwen/Qwen3-235B-A22B-Thinking-2507";
    public string temperature { get; set; }
    public string top_p { get; set; }
    public string max_tokens { get; set; }
    public string app_id { get; set; }
    public string api_key { get; set; }
    public async IAsyncEnumerable<DashScopeLlmStreamChat> SendChatStreamAsync(LlmJsonContent commonJsonContent)
    {
        DashScopeLlmJsonContent jsonContent = commonJsonContent as DashScopeLlmJsonContent;
        jsonContent.Stream = true;
        jsonContent.EnableThinking = null;
        StringBuilder contentBuilder = new StringBuilder();
        StringBuilder reasonBuilder = new StringBuilder();
        var settings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore // 忽略空值字段
        };
        await foreach (DashScopeLlmStreamChat chunk in HttpRequest.PostWithStreamingResponseAsync(
                           "https://api.siliconflow.cn/v1/chat/completions",
                           JsonConvert.SerializeObject(jsonContent,settings),
                           api_key))
        {
            contentBuilder.Append(chunk.Choices[0].Delta.Content);
            reasonBuilder.Append(chunk.Choices[0].Delta.ResoningContent);
            DashScopeLlmStreamChat fullChunk = chunk;
            fullChunk.Choices[0].Delta.Content = contentBuilder.ToString();
            fullChunk.Choices[0].Delta.ResoningContent = reasonBuilder.ToString();
            yield return fullChunk;
        }
    }

    public IAsyncEnumerable<string> SendApplicationStreamAsync(string message)
    {
        throw new System.NotImplementedException();
    }

    public Task<string> SendChatAsync(LlmJsonContent jsonContent)
    {
        throw new System.NotImplementedException();
    }

    public Task<string> SendApplicationAsync(CommonInput commonInput)
    {
        throw new System.NotImplementedException();
    }
}