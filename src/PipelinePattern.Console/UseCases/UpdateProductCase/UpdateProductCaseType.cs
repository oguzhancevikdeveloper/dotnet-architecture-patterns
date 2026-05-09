namespace PipelinePattern.Console.UseCases.UpdateProductCase;

public enum UpdateProductCaseType
{
    ProductCategorySupplierUpdate = 1
}

public class UpdateProductRequest
{
    public UpdateProductCaseType CaseType { get; set; }

    public int ProductId { get; set; }

    public decimal NewProductPrice { get; set; }

    public string NewCategoryName { get; set; } = default!;

    public string NewSupplierName { get; set; } = default!;
}