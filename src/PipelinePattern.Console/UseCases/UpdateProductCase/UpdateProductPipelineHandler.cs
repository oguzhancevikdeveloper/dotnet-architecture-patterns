using PipelinePattern.Console.Chain;
using PipelinePattern.Console.Context;
using PipelinePattern.Console.Pipeline;

namespace PipelinePattern.Console.UseCases.UpdateProductCase;

public class UpdateProductPipelineHandler : ICaseHandler<UpdateProductRequest>
{
    private readonly PostgresContext _db;

    public UpdateProductPipelineHandler(PostgresContext db)
    {
        _db = db;
    }

    public bool CanHandle(UpdateProductRequest request)
    {
        return request.CaseType == UpdateProductCaseType.ProductCategorySupplierUpdate;
    }

    public async Task HandleAsync(
        UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var context = new UpdateProductPipelineContext(request);

        var steps = new List<IPipelineStep<UpdateProductPipelineContext>>
        {
            new LoadProductStep(_db),
            new UpdateProductPriceStep(),
            new UpdateCategoryNameStep(),
            new UpdateSupplierNameStep()
        };

        var executor = new PipelineExecutor<UpdateProductPipelineContext>(
            steps,
            _db
        );

        await executor.ExecuteAsync(context, cancellationToken);
    }

    // Explicit interface implementation for non-generic ICaseHandler
    bool ICaseHandler.CanHandle(object request)
    {
        return request is UpdateProductRequest req && CanHandle(req);
    }

    Task ICaseHandler.HandleAsync(object request, CancellationToken cancellationToken)
    {
        if (request is UpdateProductRequest req)
        {
            return HandleAsync(req, cancellationToken);
        }
        return Task.CompletedTask;
    }
}