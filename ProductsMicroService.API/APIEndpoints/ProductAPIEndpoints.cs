using FluentValidation;
using FluentValidation.Results;
using ProductsMicroService.API.BusinessLogicLayer.DTO;
using ProductsMicroService.API.BusinessLogicLayer.ServiceContracts;
using ProductsMicroService.API.DataAccessLayer.Entities;

namespace ProductsMicroService.API.APIEndpoints;

public static class ProductAPIEndpoints
{
    public static IEndpointRouteBuilder MapProductAPIEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/products", async (IProductsService productService) =>
        {
            List<ProductResponse?> products = await productService.GetProductsAsync();
            return Results.Ok(products);
        });

        //  app.MapGet(ProductAPIEndpoints.GetAllProducts, async (IProductService productService) =>
        // {
        //     var products = await productService.GetAllProductsAsync();
        //     return Results.Ok(products);
        // });


        //  GET
        app.MapGet("/api/products/search/product-id/{ProductId:guid}", async (IProductsService productService, Guid ProductId) =>
       {
           ProductResponse? product = await productService.GetProductByConditional(p => p.ProductId == ProductId);
           return product is not null ? Results.Ok(product) : Results.NotFound();
       });

        // app.MapGet(ProductAPIEndpoints.GetProductById, async (int id, IProductService productService) =>
        // {
        //     var product = await productService.GetProductByIdAsync(id);
        //     return product is not null ? Results.Ok(product) : Results.NotFound();
        // });

        //  GET
        app.MapGet("/api/products/search/{SearchString}", async (IProductsService productService, string SearchString) =>
        {
            List<ProductResponse?> productsByProductName = await
            productService.GetProductsByConditional(p =>
            p.ProductName != null && p.ProductName.Contains(SearchString, StringComparison.OrdinalIgnoreCase));

            List<ProductResponse?> productsByCategory = await
            productService.GetProductsByConditional(p =>
            p.Category != null && p.Category.Contains(SearchString, StringComparison.OrdinalIgnoreCase));

            var products = productsByProductName.Union(productsByCategory);

            return Results.Ok(products);
        });


        // POST
        app.MapPost("/api/products", async (IProductsService productService,IValidator<ProductAddRequest> productAddRequestValidator, ProductAddRequest productAddRequest) =>
        {
            ValidationResult validationResult = await productAddRequestValidator.ValidateAsync(productAddRequest);
            if (!validationResult.IsValid)
            {
                Dictionary<string, string[]> errors =                 validationResult.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(group => group.Key, 
                group => group.Select(error => error.ErrorMessage).ToArray());
                
                return Results.ValidationProblem(errors);
            }

            var addedProductResponse = await productService.AddProductAsync(productAddRequest);

            if (addedProductResponse is not null)            
                return Results.Created($"/api/products/search/product-id/{addedProductResponse.ProductId}", addedProductResponse);
            else    
                return Results.Problem("Failed to create product.");            
        });

        // PUT
        app.MapPut("/api/products", async (IProductsService productService,IValidator<ProductUpdateRequest> productUpdateRequestValidator, ProductUpdateRequest productUpdateRequest) =>
        {
             ValidationResult validationResult = await productUpdateRequestValidator.ValidateAsync(productUpdateRequest);
            if (!validationResult.IsValid)
            {
                Dictionary<string, string[]> errors = validationResult.Errors.GroupBy(error => error.PropertyName).ToDictionary(group => group.Key,group => group.Select(error => error.ErrorMessage).ToArray());                
                return Results.ValidationProblem(errors);
            }

            var updatedProductResponse = await productService.UpdateProductAsync(productUpdateRequest);

            if (updatedProductResponse is not null)            
                return Results.Ok(updatedProductResponse);
            else    
                return Results.Problem("Failed to update product.");  
        });


        //  DELETE
        app.MapDelete("/api/products/{ProductID:guid}", async (IProductsService productService, Guid ProductID) =>
        {
            var deleted = await productService.DeleteProductAsync(ProductID);
            if (deleted)            
                return Results.Ok(true);
            else    
                return Results.Problem("Failed to delete product.");  
        });

        return app;
    }
}





// public static class ProductAPIEndpoints
// {
//     public const string GetAllProducts = "api/products";
//     public const string GetProductById = "api/products/{id}";
//     public const string CreateProduct = "api/products";
//     public const string UpdateProduct = "api/products/{id}";
//     public const string DeleteProduct = "api/products/{id}";
// }
