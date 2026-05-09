using Microsoft.EntityFrameworkCore;

namespace PipelinePattern.Console.Pipeline;

public class PipelineExecutor<TContext>
{
    private readonly IEnumerable<IPipelineStep<TContext>> _steps;
    private readonly DbContext _dbContext;

    public PipelineExecutor(IEnumerable<IPipelineStep<TContext>> steps,DbContext dbContext)
    {
        _steps = steps;
        _dbContext = dbContext;
    }

    public async Task ExecuteAsync(TContext context, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            foreach (var step in _steps) await step.ExecuteAsync(context, cancellationToken);

            await _dbContext.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}