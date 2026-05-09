namespace PipelinePattern.Console.Pipeline;

public interface IPipelineStep<TContext>
{
    Task ExecuteAsync(TContext context, CancellationToken cancellationToken = default);
}
