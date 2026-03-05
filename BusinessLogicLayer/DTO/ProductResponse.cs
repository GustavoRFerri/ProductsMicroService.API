namespace ProductsMicroService.API.BusinessLogicLayer.DTO;

public record ProductResponse(Guid ProductId, string? ProductName, CategoryOptions Category, double? UnitPrice, int? StockQuantity)
{
    public ProductResponse() : this(default, default, default, default, default)
    {
        
    }
}
    
        
        