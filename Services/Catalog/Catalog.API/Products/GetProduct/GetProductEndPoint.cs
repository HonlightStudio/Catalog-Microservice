using Carter;
using Catalog.API.Models;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Catalog.API.Products.GetProduct;



public record GetProductsResponse(IEnumerable<Product> Products);
public class GetProductEndPoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app) 
    {
        app.MapGet("/products", async (ISender sender) =>
        {
            var result = await sender.Send(new GetProductQuery());
            var response = result.Adapt<GetProductsResponse>();
            return Results.Ok(response);
        });
    }
}