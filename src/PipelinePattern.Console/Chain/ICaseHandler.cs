namespace PipelinePattern.Console.Chain;

public interface ICaseHandler
{
    bool CanHandle(object request);
    Task HandleAsync(object request, CancellationToken cancellationToken = default);
}

public interface ICaseHandler<in T> : ICaseHandler
{
}
