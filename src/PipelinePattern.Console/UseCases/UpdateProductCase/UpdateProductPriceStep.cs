using PipelinePattern.Console.Pipeline;

namespace PipelinePattern.Console.UseCases.UpdateProductCase;

public class UpdateProductPriceStep : IPipelineStep<UpdateProductPipelineContext>
{
    public Task ExecuteAsync(UpdateProductPipelineContext context, CancellationToken cancellationToken = default)
    {
        context.Product.UnitPrice = context.Product.UnitPrice;

        //context.Product.UnitPrice = context.Request.NewProductPrice;

        System.Console.WriteLine("Step 2: Product price memory üzerinde değiştirildi.");

        return Task.CompletedTask;
    }
}
