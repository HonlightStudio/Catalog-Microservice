using Carter;
using Catalog.API.Products.CreateProduct;

namespace Catalog.API;

public static class CarterConfig
{
    public static IServiceCollection UseCarter(this IServiceCollection app)
    {
        app.AddCarter(configurator: configurator => configurator.WithModule<CreateProductEndPoint>());
        return app;
    }
}