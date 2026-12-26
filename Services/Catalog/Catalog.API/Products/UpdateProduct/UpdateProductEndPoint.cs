using Carter;
using Mapster;
using MediatR;

namespace Catalog.API.Products.UpdateProduct;


public record UpdateProductRequest(Guid Id, string Name, string Description, decimal Price);
public record UpdateProductResponse(Guid Id);
public class UpdateProductEndPoint:ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/product/Update/", async (UpdateProductRequest request, ISender sender) =>
        {
            var command = new UpdateProductCommand(request.Id, request.Name, request.Description, request.Price);
            var result = await sender.Send(command);
            return Results.Ok(result.Adapt<UpdateProductResponse>());
        });
    }
}