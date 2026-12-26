using BuildingBlocks.Abstractions.CQRS.Commands;
using Catalog.API.Exceptions;
using Catalog.API.Models;
using Marten;

namespace Catalog.API.Products.UpdateProduct;


public record UpdateProductCommand(Guid Id,string Name, string Description, decimal Price):ICommand<UpdateProductResult>;
public record UpdateProductResult(Guid Id);

public class UpdateProductHandler(IDocumentSession session) : ICommandHandler<UpdateProductCommand,UpdateProductResult>
{
    public async Task<UpdateProductResult> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await session.LoadAsync<Product>(request.Id, cancellationToken);
        if (product is null)
            throw new ProductNotFoundException($"product with id {request.Id} not found");
        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        
        session.Update(product);
        await session.SaveChangesAsync(cancellationToken);
        return new UpdateProductResult(product.Id);
        
    }
}