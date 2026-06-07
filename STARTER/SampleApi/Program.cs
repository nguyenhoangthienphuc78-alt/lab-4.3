namespace SampleApi;

using SampleApi.Services;
using SampleApi.DTOs;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/products", async (IProductService svc, CancellationToken ct) =>
    Results.Ok(await svc.GetAllAsync(ct)));

app.MapGet("/products/{id:int}", async (int id, IProductService svc, CancellationToken ct) =>
{
    var product = await svc.GetByIdAsync(id, ct);
    return product is null ? Results.NotFound() : Results.Ok(product);
});

app.MapPost("/products", async (CreateProductDto dto, IProductService svc, CancellationToken ct) =>
{
    var created = await svc.CreateAsync(dto, ct);
    return Results.Created($"/products/{created.Id}", created);
});

app.Run();