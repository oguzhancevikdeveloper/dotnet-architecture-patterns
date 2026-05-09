using PipelinePattern.Console.Pipeline;

namespace PipelinePattern.Console.UseCases.UpdateProductCase;

public class UpdateCategoryNameStep : IPipelineStep<UpdateProductPipelineContext>
{
    public Task ExecuteAsync(
        UpdateProductPipelineContext context,
        CancellationToken cancellationToken = default)
    {
        if (context.Product.Category is null)
            throw new InvalidOperationException("Product category bilgisi yüklenmemiş.");

        context.Product.Category.CategoryName = context.Request.NewCategoryName;

        System.Console.WriteLine("Step 3: Category name memory üzerinde değiştirildi.");

        return Task.CompletedTask;
    }
}
