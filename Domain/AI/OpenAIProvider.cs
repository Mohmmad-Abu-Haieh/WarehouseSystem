using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Domain.AI.Models;
using Domain.AI.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Domain.AI;

public class OpenAIProvider : IAIProvider
{
    private readonly HttpClient _httpClient;
    private readonly AIOptions _options;
    private readonly ILogger<OpenAIProvider> _logger;

    public OpenAIProvider(HttpClient httpClient, IOptions<AIOptions> options, ILogger<OpenAIProvider> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<ProviderChatResponse> ChatAsync(
        IReadOnlyList<ProviderChatMessage> messages,
        IReadOnlyList<ToolDefinition> tools,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new InvalidOperationException("AI API key is not configured.");
        }

        var payload = new
        {
            model = _options.Model,
            messages = messages.Select(m => MapMessage(m)).ToList(),
            tools = tools.Select(t => new
            {
                type = "function",
                function = new
                {
                    name = t.Name,
                    description = t.Description,
                    parameters = t.ParametersSchema
                }
            }).ToList()
        };

        var request = new HttpRequestMessage(HttpMethod.Post, $"{_options.BaseUrl.TrimEnd('/')}/chat/completions")
        {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);

        var response = await _httpClient.SendAsync(request, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("OpenAI API error: {StatusCode} {Body}", response.StatusCode, body);
            throw new InvalidOperationException("AI provider returned an error.");
        }

        using var doc = JsonDocument.Parse(body);
        var choice = doc.RootElement.GetProperty("choices")[0].GetProperty("message");

        var result = new ProviderChatResponse
        {
            Content = choice.TryGetProperty("content", out var contentEl) && contentEl.ValueKind != JsonValueKind.Null
                ? contentEl.GetString()
                : null
        };

        if (choice.TryGetProperty("tool_calls", out var toolCallsEl))
        {
            foreach (var toolCall in toolCallsEl.EnumerateArray())
            {
                var function = toolCall.GetProperty("function");
                result.ToolCalls.Add(new ProviderToolCall
                {
                    Id = toolCall.GetProperty("id").GetString(),
                    Name = function.GetProperty("name").GetString(),
                    ArgumentsJson = function.GetProperty("arguments").GetString() ?? "{}"
                });
            }
        }

        return result;
    }

    private static object MapMessage(ProviderChatMessage message)
    {
        if (message.Role == "assistant" && message.ToolCalls != null && message.ToolCalls.Count > 0)
        {
            return new
            {
                role = "assistant",
                content = message.Content,
                tool_calls = message.ToolCalls.Select(tc => new
                {
                    id = tc.Id,
                    type = "function",
                    function = new { name = tc.Name, arguments = tc.ArgumentsJson }
                }).ToList()
            };
        }

        if (message.Role == "tool")
        {
            return new
            {
                role = "tool",
                tool_call_id = message.ToolCallId,
                content = message.Content
            };
        }

        return new { role = message.Role, content = message.Content };
    }
}
