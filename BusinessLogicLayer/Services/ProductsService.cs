using System.Linq.Expressions;
using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using ProductsMicroService.API.BusinessLogicLayer.DTO;
using ProductsMicroService.API.BusinessLogicLayer.ServiceContracts;
using ProductsMicroService.API.DataAccessLayer.Entities;
using ProductsMicroService.API.DataAccessLayer.RepositoryContracts;

namespace ProductsMicroService.API.BusinessLogicLayer.Services;

public class ProductsService : IProductsService
{
    private readonly IValidator<ProductAddRequest> _addRequestValidator;
    private readonly IValidator<ProductUpdateRequest> _updateRequestValidator;
    private readonly IMapper _mapper;
    private readonly IProductsRepository _productsRepository;

    public ProductsService(IMapper mapper, IProductsRepository productsRepository, IValidator<ProductAddRequest> addRequestValidator, IValidator<ProductUpdateRequest> updateRequestValidator)
    {
        _mapper = mapper;
        _productsRepository = productsRepository;
        _addRequestValidator = addRequestValidator;
        _updateRequestValidator = updateRequestValidator;
    }

    public async Task<ProductResponse?> AddProductAsync(ProductAddRequest request)
    {
        ValidationResult validationResult = await _addRequestValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            string errorMessage = string.Join(", ", validationResult.Errors.Select(temp => temp.ErrorMessage));

            validationResult.Errors.Select(temp => temp.ErrorMessage).ToList();
            throw new ValidationException("Product add request is not valid.");
        }
        var product = _mapper.Map<Product>(request);

        product.FeeName = "Standard Fee";
        product.Amount = 10.0; 

        var addedProduct = await _productsRepository.AddProductAsync(product);
        if (addedProduct == null)
            throw new Exception("Failed to add product.");

        return _mapper.Map<ProductResponse>(addedProduct);
    }

    public async Task<bool> DeleteProductAsync(Guid productId)
    {
        Product? existingProduct = await _productsRepository.GetProductByConditional(p => p.ProductId == productId);
        if (existingProduct == null) throw new Exception("Product not found.");
        return await _productsRepository.DeleteProductAsync(productId);
    }

    public async Task<ProductResponse?> GetProductByConditional(Expression<Func<Product, bool>> conditionExpression)
    {
        var product = await _productsRepository.GetProductByConditional(conditionExpression);
        if (product == null)
            return null;
        return _mapper.Map<ProductResponse?>(product);
    }


    public async Task<List<ProductResponse?>> GetProductsAsync()
    {        
        IEnumerable<ProductResponse?> productResponses = new List<ProductResponse?>();
        
        try
        {
           IEnumerable<Product?> products = await _productsRepository.GetProductsAsync();

           IList<Product?> productsList = products.ToList();
           List<Product?> productsList2 = products.ToList();

           productsList.Add(null);
           productsList2.Add(null);


           productResponses = _mapper.Map<IEnumerable<ProductResponse>>(products);
            
        }
        catch (Exception ex)
        {
            // Log the exception (you can use a logging framework here)
            Console.WriteLine($"An error occurred while fetching products: {ex.Message}");
            throw; // Re-throw the exception after logging it
        }

        return productResponses.ToList();
    }

    public async Task<List<ProductResponse?>> GetProductsByConditional(Expression<Func<Product, bool>> conditionExpression)
    {
        IEnumerable<ProductResponse?> productResponses = new List<ProductResponse?>();

        try
        {
            IEnumerable<Product?> products = await _productsRepository.GetProductsByConditional(conditionExpression);
            productResponses = _mapper.Map<IEnumerable<ProductResponse>>(products);
        }
        catch (Exception ex)
        {
            // Log the exception (you can use a logging framework here)
            Console.WriteLine($"An error occurred while fetching products: {ex.Message}");
            throw; // Re-throw the exception after logging it
        }
        return productResponses.ToList();
    }


    public async Task<ProductResponse?> UpdateProductAsync(ProductUpdateRequest productUpdateRequest)
    {
        var product = await _productsRepository.GetProductByConditional(product => product.ProductId == productUpdateRequest.ProductID);
        if (product == null)
            return null;

        var validationResult = await _updateRequestValidator.ValidateAsync(productUpdateRequest);

        if (!validationResult.IsValid)
        {
            validationResult.Errors.Select(temp => temp.ErrorMessage).ToList();
            throw new ValidationException("Product update request is not valid.");
        }

        product = _mapper.Map<Product>(productUpdateRequest);
        var updatedProduct = await _productsRepository.UpdateProductAsync(product);
        return _mapper.Map<ProductResponse>(updatedProduct);
    }

}
