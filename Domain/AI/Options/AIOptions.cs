namespace Domain.AI.Options;

public class AIOptions
{
    public const string SectionName = "AI";

    public string Provider { get; set; } = "OpenAI";
    public string Model { get; set; } = "gpt-4o-mini";
    public string ApiKey { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = "https://api.openai.com/v1";
    public int MaxAgentIterations { get; set; } = 6;
    public int ConversationRetentionMinutes { get; set; } = 120;
}
