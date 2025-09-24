using Exercise3_RestApi.Models;
using Exercise3_RestApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddOpenApi();
builder.Services.AddSingleton<IProductService, ProductService>();

// Configure to run on port 5100 as specified
builder.WebHost.UseUrls("http://localhost:5100");

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Product API endpoints
app.MapGet("/api/products", async (IProductService productService) =>
{
    var products = await productService.GetAllProductsAsync();
    return Results.Ok(products);
})
.WithName("GetAllProducts")
.WithSummary("Returns all products");

app.MapGet("/api/products/{id:int}", async (int id, IProductService productService) =>
{
    var product = await productService.GetProductByIdAsync(id);
    return product is not null ? Results.Ok(product) : Results.NotFound();
})
.WithName("GetProductById")
.WithSummary("Returns a specific product");

app.MapPost("/api/products", async (Product product, IProductService productService) =>
{
    if (string.IsNullOrWhiteSpace(product.Name))
    {
        return Results.BadRequest("Product name is required");
    }
    
    var createdProduct = await productService.CreateProductAsync(product);
    return Results.Created($"/api/products/{createdProduct.Id}", createdProduct);
})
.WithName("CreateProduct")
.WithSummary("Adds a new product");

app.MapPut("/api/products/{id:int}", async (int id, Product product, IProductService productService) =>
{
    if (string.IsNullOrWhiteSpace(product.Name))
    {
        return Results.BadRequest("Product name is required");
    }
    
    var updatedProduct = await productService.UpdateProductAsync(id, product);
    return updatedProduct is not null ? Results.Ok(updatedProduct) : Results.NotFound();
})
.WithName("UpdateProduct")
.WithSummary("Updates a product");

app.MapDelete("/api/products/{id:int}", async (int id, IProductService productService) =>
{
    var deleted = await productService.DeleteProductAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound();
})
.WithName("DeleteProduct")
.WithSummary("Deletes a product");

app.Run();
