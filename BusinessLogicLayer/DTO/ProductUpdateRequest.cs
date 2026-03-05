namespace ProductsMicroService.API.BusinessLogicLayer.DTO;

public record ProductUpdateRequest(Guid ProductID, string? ProductName, CategoryOptions Category, double? UnitPrice, int? StockQuantity)
{
    public ProductUpdateRequest() : this(default, default, default, default, default)
    {
        
    }
}
    
        
        
    
