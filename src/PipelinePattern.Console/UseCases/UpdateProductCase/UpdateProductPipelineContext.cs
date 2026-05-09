using System;
using System.Collections.Generic;
using System.Text;
using PipelinePattern.Console.Entities;

namespace PipelinePattern.Console.UseCases.UpdateProductCase;

public class UpdateProductPipelineContext
{
    public UpdateProductPipelineContext(UpdateProductRequest request)
    {
        Request = request;
    }

    public UpdateProductRequest Request { get; }

    public Product Product { get; set; } = default!;
}
