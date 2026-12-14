using Catalog.API.Models;
using MediatR;

namespace Catalog.API.Products.CreateProduct;


public record CreateProductCommand(string Name, string Description,string? FileLUrl ,decimal Price, List<string> Categories)
    :IRequest<CreateProductCommandResult>;

public record CreateProductCommandResult(Guid Id);

internal class CreateProductCommandHandler :IRequestHandler<CreateProductCommand,CreateProductCommandResult>
{
    public async Task<CreateProductCommandResult> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}