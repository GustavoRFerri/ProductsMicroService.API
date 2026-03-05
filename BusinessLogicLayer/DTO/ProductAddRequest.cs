namespace ProductsMicroService.API.BusinessLogicLayer.DTO;

public record ProductAddRequest(string? ProductName, CategoryOptions Category, double? UnitPrice, int? StockQuantity)
{
    public ProductAddRequest() : this(default, default, default, default)
    {
        
    }
}
    
        
        
    
