using BuildingBlocks.Abstractions.CQRS.Commands;
using Catalog.API.Models;
using Marten;

namespace Catalog.API.Products.CreateProduct;


public record CreateProductCommand(string Name, string Description,string? FileLUrl ,decimal Price, List<string> Categories)
    :ICommand<CreateProductCommandResult>;

public record CreateProductCommandResult(Guid Id);

internal class CreateProductCommandHandler(IDocumentSession session) :ICommandHandler<CreateProductCommand,CreateProductCommandResult>
{   
    public async Task<CreateProductCommandResult> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var product = new Product(command.Name, command.Description, command.Price, command.FileLUrl);
        
        
        session.Store(product);
        await session.SaveChangesAsync(cancellationToken);
        
        return new CreateProductCommandResult(product.Id);
    }
}