using Microsoft.Agents.AI;

namespace Agents.CLI;

public class RagProvider : AIContextProvider
{
    protected override ValueTask<AIContext> ProvideAIContextAsync(InvokingContext context, CancellationToken cancellationToken = default)
    {
        return base.ProvideAIContextAsync(context, cancellationToken);
    }
}