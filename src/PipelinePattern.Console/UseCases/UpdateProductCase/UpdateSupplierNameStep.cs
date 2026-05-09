using System;
using System.Collections.Generic;
using System.Text;
using PipelinePattern.Console.Pipeline;

namespace PipelinePattern.Console.UseCases.UpdateProductCase;

public class UpdateSupplierNameStep : IPipelineStep<UpdateProductPipelineContext>
{
    public Task ExecuteAsync(
        UpdateProductPipelineContext context,
        CancellationToken cancellationToken = default)
    {
        if (context.Product.Supplier is null)
            throw new InvalidOperationException("Product supplier bilgisi yüklenmemiş.");

        context.Product.Supplier.CompanyName = context.Request.NewSupplierName;

        System.Console.WriteLine("Step 4: Supplier name memory üzerinde değiştirildi.");

        return Task.CompletedTask;
    }
}
