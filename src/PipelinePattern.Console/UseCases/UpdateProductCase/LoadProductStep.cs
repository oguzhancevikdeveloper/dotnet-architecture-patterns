using Microsoft.EntityFrameworkCore;
using PipelinePattern.Console.Context;
using PipelinePattern.Console.Pipeline;

namespace PipelinePattern.Console.UseCases.UpdateProductCase;

public class LoadProductStep : IPipelineStep<UpdateProductPipelineContext>
{
    private readonly PostgresContext _db;

    public LoadProductStep(PostgresContext db)
    {
        _db = db;
    }

    public async Task ExecuteAsync(
        UpdateProductPipelineContext context,
        CancellationToken cancellationToken = default)
    {
        var product = await _db.Products
            .Include(x => x.Category)
            .Include(x => x.Supplier)
            .FirstOrDefaultAsync(
                x => x.ProductId == context.Request.ProductId,
                cancellationToken);

        if (product is null)throw new InvalidOperationException("Product bulunamadı.");

        context.Product = product;

        System.Console.WriteLine("Step 1: Product DB'den yüklendi.");

    }
}
