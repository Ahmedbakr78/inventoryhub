using InventoryHub.Models;
using InventoryHub.Services;
using Microsoft.AspNetCore.ResponseCompression;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<ProductService>();
// Performance: compress JSON responses.
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});

var app = builder.Build();

app.UseResponseCompression();
app.UseDefaultFiles();
app.UseStaticFiles();

// JSON API with a uniform envelope: { success, data, error, page, pageSize, total }
var api = app.MapGroup("/api");

api.MapGet("/products", (string? search, int? page, int? pageSize, HttpContext http, ProductService products) =>
{
    var p = Math.Max(1, page ?? 1);
    var size = Math.Clamp(pageSize ?? 10, 1, 50);
    // Performance: let the browser reuse unchanged responses.
    http.Response.Headers.CacheControl = "public, max-age=10";
    http.Response.Headers.ETag = products.ETag();
    var (items, total) = products.Query(search, p, size);
    return Results.Ok(ApiResponse<object>.Ok(items, p, size, total));
});

api.MapGet("/products/{id:int}", (int id, ProductService products) =>
    products.Get(id) is Product product
        ? Results.Ok(ApiResponse<Product>.Ok(product))
        : Results.NotFound(ApiResponse<Product>.Fail($"Product {id} was not found.")));

api.MapPost("/products", (ProductInput input, ProductService products) =>
{
    var errors = input.Validate();
    if (errors.Count > 0)
    {
        return Results.BadRequest(ApiResponse<Product>.Fail(string.Join(" ", errors)));
    }
    var created = products.Add(input);
    return Results.Created($"/api/products/{created.Id}", ApiResponse<Product>.Ok(created));
});

api.MapPut("/products/{id:int}", (int id, ProductInput input, ProductService products) =>
{
    var errors = input.Validate();
    if (errors.Count > 0)
    {
        return Results.BadRequest(ApiResponse<Product>.Fail(string.Join(" ", errors)));
    }
    var updated = products.Update(id, input);
    return updated is null
        ? Results.NotFound(ApiResponse<Product>.Fail($"Product {id} was not found."))
        : Results.Ok(ApiResponse<Product>.Ok(updated));
});

api.MapDelete("/products/{id:int}", (int id, ProductService products) =>
    products.Delete(id)
        ? Results.Ok(ApiResponse<string>.Ok("deleted"))
        : Results.NotFound(ApiResponse<string>.Fail($"Product {id} was not found.")));

app.Run();
