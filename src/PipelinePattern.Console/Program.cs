using Microsoft.EntityFrameworkCore;
using PipelinePattern.Console.Chain;
using PipelinePattern.Console.Context;
using PipelinePattern.Console.UseCases.UpdateProductCase;
using ICaseHandler = PipelinePattern.Console.Chain.ICaseHandler;

await using var db = new PostgresContext();

var request = new UpdateProductRequest
{
    CaseType = UpdateProductCaseType.ProductCategorySupplierUpdate,
    ProductId = 1,
    NewProductPrice = 35.75m,
    NewCategoryName = "UpCategoryName",
    NewSupplierName = "UpdSupplierName"
};

var handlers = new List<ICaseHandler>
{
    new UpdateProductPipelineHandler(db),
    new UnsupportedCaseHandler()
};

var chain = new CaseChain(handlers);

await chain.HandleAsync(request);

var product = await db.Products
    .Include(x => x.Category)
    .Include(x => x.Supplier)
    .FirstAsync(x => x.ProductId == request.ProductId);

Console.WriteLine();
Console.WriteLine("Final DB State");
Console.WriteLine($"Product  : {product.ProductName}");
Console.WriteLine($"Price    : {product.UnitPrice}");
Console.WriteLine($"Category : {product.Category?.CategoryName}");
Console.WriteLine($"Supplier : {product.Supplier?.CompanyName}");
