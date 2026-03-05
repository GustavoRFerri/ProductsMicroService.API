using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ProductsMicroService.API.DataAccessLayer.Context;
using ProductsMicroService.API.DataAccessLayer.Entities;
using ProductsMicroService.API.DataAccessLayer.RepositoryContracts;

namespace ProductsMicroService.API.DataAccessLayer.Repositories;

public class ProductsRepository : IProductsRepository
{
    private readonly Context.ApplicationDbContext _dbcontext;

    public ProductsRepository(ApplicationDbContext context)
    {
        _dbcontext = context;
    }

    public async Task<Product?> AddProductAsync(Product product)
    {
        _dbcontext.Products.Add(product);
        await _dbcontext.SaveChangesAsync();
        return product;
    }

    public async Task<bool> DeleteProductAsync(Guid productId)
    {
        var existingProduct = await _dbcontext.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
        if (existingProduct == null)
            return false;

        _dbcontext.Products.Remove(existingProduct);
        int rowsAffected = await _dbcontext.SaveChangesAsync();
        return rowsAffected > 0;
    }

    public async Task<Product?> GetProductByConditional(Expression<Func<Product, bool>> conditionalExpression)
    {
        var fdffd = await _dbcontext.Products.FirstOrDefaultAsync(conditionalExpression);

        return await _dbcontext.Products.FirstOrDefaultAsync(conditionalExpression);
    }


    public async Task<IEnumerable<Product?>> GetProductsByConditional(Expression<Func<Product, bool>> conditionalExpression)
    {
        return await _dbcontext.Products.Where(conditionalExpression).ToListAsync();
    }
    

    public async Task<IEnumerable<Product>> GetProductsAsync()
    {      

        try        
        {            
            var products = await _dbcontext.Products.ToListAsync();            
            return products;
        }
        catch (Exception ex)
        {
            // Log the exception (you can use a logging framework like Serilog, NLog, etc.)
            Console.WriteLine($"An error occurred while retrieving products: {ex.Message}");
            // Optionally, you can rethrow the exception or return an empty list
            throw; // Rethrow the exception to be handled by the calling code
            // return new List<Product>(); // Return an empty list if you prefer not to throw
        }
        finally
        {
            // Any cleanup code if necessary
        }
    }

    public async Task<Product?> UpdateProductAsync(Product product)
    {
        Product? existingProduct = await _dbcontext.Products.FirstOrDefaultAsync(p => p.ProductId == product.ProductId);
        if (existingProduct == null)
            return null;

        existingProduct.ProductName = product.ProductName;
        existingProduct.UnitPrice = product.UnitPrice;
        existingProduct.Stock = product.Stock;
        existingProduct.Category = product.Category;

        _dbcontext.Products.Update(existingProduct);
        _dbcontext.SaveChanges();

        return existingProduct;
    }

}