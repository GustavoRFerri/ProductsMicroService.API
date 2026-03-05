using System.Linq.Expressions;
using ProductsMicroService.API.BusinessLogicLayer.DTO;
using ProductsMicroService.API.DataAccessLayer.Entities;

namespace ProductsMicroService.API.BusinessLogicLayer.ServiceContracts;

public interface IProductsService
{
    Task<List<ProductResponse?>> GetProductsAsync();   
    Task<List<ProductResponse?>> GetProductsByConditional(Expression<Func<Product, bool>> conditionExpression);
    Task<ProductResponse?> GetProductByConditional(Expression<Func<Product, bool>> conditionExpression);
    Task<ProductResponse?> AddProductAsync(ProductAddRequest productAddRequest);
    Task<ProductResponse?> UpdateProductAsync(ProductUpdateRequest productUpdateRequest);
    Task<bool> DeleteProductAsync(Guid productId);
    
}
