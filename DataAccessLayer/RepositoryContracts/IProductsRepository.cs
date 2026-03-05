using System.Linq.Expressions;
using ProductsMicroService.API.DataAccessLayer.Entities;

namespace ProductsMicroService.API.DataAccessLayer.RepositoryContracts;

public interface IProductsRepository
{
    Task<IEnumerable<Product>> GetProductsAsync();

    Task<IEnumerable<Product?>> GetProductsByConditional(Expression<Func<Product, bool>> conditionalExpression);

    Task<Product?> GetProductByConditional(Expression<Func<Product, bool>> conditionalExpression);

    Task<Product?> AddProductAsync(Product product);

    Task<Product?> UpdateProductAsync(Product product);
    
    Task<bool> DeleteProductAsync(Guid productId);

}