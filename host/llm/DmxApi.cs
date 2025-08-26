using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using LinkToolAddin.common;
using LinkToolAddin.host.llm.entity;
using LinkToolAddin.host.llm.entity.stream;
using Newtonsoft.Json;

namespace LinkToolAddin.host.llm;

public class DmxApi : Llm
{
    public string model { get; set; } = "gpt-4o";
    public string temperature { get; set; }
    public string top_p { get; set; }
    public string max_tokens { get; set; }
    public string app_id { get; set; }
    public string api_key { get; set; }
    public async IAsyncEnumerable<DashScopeLlmStreamChat> SendChatStreamAsync(LlmJsonContent commonJsonContent)
    {
        DashScopeLlmJsonContent jsonContent = commonJsonContent as DashScopeLlmJsonContent;
        jsonContent.Stream = true;
        StringBuilder contentBuilder = new StringBuilder();
        StringBuilder reasonBuilder = new StringBuilder();
        await foreach (DashScopeLlmStreamChat chunk in HttpRequest.PostWithStreamingResponseAsync(
                           "https://www.dmxapi.cn/v1/chat/completions",
                           JsonConvert.SerializeObject(jsonContent),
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

    public async Task<DmxModelListResult> GetAvailableModels()
    {
        using (var httpClient = new HttpClient())
        {
            try
            {
                // 设置基础地址
                httpClient.BaseAddress = new Uri("https://www.dmxapi.cn/");
                
                // 设置超时时间（-1 表示无超时，这里设置为 TimeSpan.FromMinutes(5) 表示5分钟超时）
                httpClient.Timeout = TimeSpan.FromMinutes(5);
                
                // 添加请求头
                httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer sk-VQeuLUmhO1LL8H97tFj5kuWOqGFD4CFRmAsdqhxkmkYxUUlP");
                httpClient.DefaultRequestHeaders.Add("User-Agent", "Apifox/1.0.0 (https://apifox.com)");
                httpClient.DefaultRequestHeaders.Add("Accept", "*/*");
                httpClient.DefaultRequestHeaders.Add("Host", "www.dmxapi.cn");
                
                // 发送 GET 请求
                HttpResponseMessage response = await httpClient.GetAsync("v1/models");
                
                // 确保响应成功
                response.EnsureSuccessStatusCode();
                
                // 读取响应内容
                string responseBody = await response.Content.ReadAsStringAsync();
                
                // 输出结果
                DmxModelListResult modelListResult = JsonConvert.DeserializeObject<DmxModelListResult>(responseBody);
                return modelListResult;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"请求错误: {ex.Message}");
                return null;
            }
            catch (TaskCanceledException ex)
            {
                Console.WriteLine($"请求超时: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发生错误: {ex.Message}");
                return null;
            }
        }
    }
}