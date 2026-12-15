using Microsoft.Agents.AI;

namespace Agents.CLI;

// TODO: implement a context provider that can store and provide sentiment analysis context for the agent
public class SentimentContextProvider : AIContextProvider
{

    protected override ValueTask<AIContext> ProvideAIContextAsync(InvokingContext context, CancellationToken cancellationToken = default)
    {
        return base.ProvideAIContextAsync(context, cancellationToken);
    }

    protected override ValueTask StoreAIContextAsync(InvokedContext context, CancellationToken cancellationToken = default)
    {
        return base.StoreAIContextAsync(context, cancellationToken);
    }
}