using BuildingBlocks.Abstractions.CQRS.Queries;
using Carter;
using Catalog.API.Models;
using Marten;
using MediatR;

namespace Catalog.API.Products.GetProduct;

public record GetProductsResult(IEnumerable<Product> Products);
public record GetProductQuery : IQuery<GetProductsResult>;
public class GetProductHandler(IDocumentSession session):IQueryHandler<GetProductQuery,GetProductsResult>
{
    public async Task<GetProductsResult> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        var product = await session.Query<Product>().ToListAsync(cancellationToken);
        return new GetProductsResult(product);
    }
}