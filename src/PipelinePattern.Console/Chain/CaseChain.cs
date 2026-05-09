using PipelinePattern.Console.UseCases.UpdateProductCase;

namespace PipelinePattern.Console.Chain;

public class CaseChain
{
    private readonly IEnumerable<ICaseHandler> _handlers;

    public CaseChain(IEnumerable<ICaseHandler> handlers)
    {
        _handlers = handlers;
    }

    public async Task HandleAsync(
        UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        foreach (var handler in _handlers)
        {
            if (!handler.CanHandle(request))
                continue;

            await handler.HandleAsync(request, cancellationToken);
            return;
        }

        throw new InvalidOperationException("Bu request için uygun handler bulunamadı.");
    }
}
