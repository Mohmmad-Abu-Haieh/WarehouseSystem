namespace Domain.AI.Models;

public class AIChatRequest
{
    public string Message { get; set; }
    public string ConversationId { get; set; }
    public PageContext PageContext { get; set; }
    public bool ConfirmPendingAction { get; set; }
    public bool CancelPendingAction { get; set; }
}

public class PageContext
{
    public string CurrentPage { get; set; }
    public string Entity { get; set; }
    public string EntityId { get; set; }
}

public class AIRequestContext
{
    public Guid UserId { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
    public PageContext PageContext { get; set; }
}

public class AIChatResponse
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public bool RequiresConfirmation { get; set; }
    public string Action { get; set; }
    public string ConversationId { get; set; }
    public PendingActionInfo PendingAction { get; set; }
}

public class PendingActionInfo
{
    public string Summary { get; set; }
    public string ToolName { get; set; }
}

public class ConversationMessage
{
    public string Role { get; set; }
    public string Content { get; set; }
    public string ToolCallId { get; set; }
    public string ToolName { get; set; }
}

public class PendingToolAction
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ToolName { get; set; }
    public string ArgumentsJson { get; set; }
    public string Summary { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class ConversationState
{
    public string Id { get; set; }
    public Guid UserId { get; set; }
    public List<ConversationMessage> Messages { get; set; } = new();
    public PendingToolAction PendingAction { get; set; }
    public Dictionary<string, object> ContextData { get; set; } = new();
    public DateTime LastAccessedAt { get; set; } = DateTime.UtcNow;
}

public class ToolExecutionResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public object Data { get; set; }
}

public class ProviderChatMessage
{
    public string Role { get; set; }
    public string Content { get; set; }
    public List<ProviderToolCall> ToolCalls { get; set; }
    public string ToolCallId { get; set; }
}

public class ProviderToolCall
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string ArgumentsJson { get; set; }
}

public class ProviderChatResponse
{
    public string Content { get; set; }
    public List<ProviderToolCall> ToolCalls { get; set; } = new();
    public bool HasToolCalls => ToolCalls != null && ToolCalls.Count > 0;
}

public class ToolDefinition
{
    public string Name { get; set; }
    public string Description { get; set; }
    public object ParametersSchema { get; set; }
    public bool RequiresConfirmation { get; set; }
    public string[] AllowedRoles { get; set; }
}
