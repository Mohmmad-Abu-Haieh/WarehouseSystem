using Domain.AI.Models;

namespace Domain.AI;

public interface IAIProvider
{
    Task<ProviderChatResponse> ChatAsync(
        IReadOnlyList<ProviderChatMessage> messages,
        IReadOnlyList<ToolDefinition> tools,
        CancellationToken cancellationToken = default);
}
