using Carter;
using Catalog.API.Products.CreateProduct;
using Catalog.API.Products.GetProduct;

namespace Catalog.API;

public static class CarterConfig
{
    public static IServiceCollection UseCarter(this IServiceCollection app)
    {
        app.AddCarter(configurator: configurator => configurator.WithModule<CreateProductEndPoint>());
        app.AddCarter(configurator: configurator => configurator.WithModule<GetProductEndPoint>());
        return app;
    }
}