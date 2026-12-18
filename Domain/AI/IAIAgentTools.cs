using Domain.AI.Models;

namespace Domain.AI;

public interface IAIAgentTools
{
    Task<ToolExecutionResult> ExecuteAsync(string toolName, string argumentsJson, AIRequestContext context, ConversationState conversation);
}
