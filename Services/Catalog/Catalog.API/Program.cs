using Carter;
using Catalog.API;
using Catalog.API.Products.CreateProduct;
using Marten;

var builder = WebApplication.CreateBuilder(args);

builder.Services.UseCarter();

builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssemblies(typeof(Program).Assembly);
});

builder.Services.AddMarten(opts =>
{
    opts.Connection(builder.Configuration.GetConnectionString("DefaultConnection")!);
    
}).UseLightweightSessions();

var app = builder.Build();

app.MapCarter();


app.Run();