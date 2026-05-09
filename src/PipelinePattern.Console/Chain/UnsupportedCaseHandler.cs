namespace PipelinePattern.Console.Chain;

public class UnsupportedCaseHandler : ICaseHandler
{
    public bool CanHandle(object request)
    {
        // This is a fallback handler that catches all unhandled cases
        return true;
    }

    public Task HandleAsync(object request, CancellationToken cancellationToken = default)
    {
        System.Console.WriteLine($"Unsupported case type: {request?.GetType().Name ?? "null"}");
        return Task.CompletedTask;
    }
}
