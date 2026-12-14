using BuildingBlocks.Abstractions.CQRS.Commands;
using Catalog.API.Models;
using MediatR;

namespace Catalog.API.Products.CreateProduct;


public record CreateProductCommand(string Name, string Description,string? FileLUrl ,decimal Price, List<string> Categories)
    :ICommand<CreateProductCommandResult>;

public record CreateProductCommandResult(Guid Id);

internal class CreateProductCommandHandler :ICommandHandler<CreateProductCommand,CreateProductCommandResult>
{
    public async Task<CreateProductCommandResult> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var product = new Product(command.Name, command.Description, command.Price, command.FileLUrl);
        
        
        return new CreateProductCommandResult(product.Id);
    }
}