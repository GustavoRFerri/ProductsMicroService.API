using System.ComponentModel.DataAnnotations;

namespace ProductsMicroService.API.DataAccessLayer.Entities;

public class Product : Fees
{

    [Key]
    public Guid ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? Category { get; set; }
    public double? UnitPrice { get; set; }
    public int? Stock { get; set; }  
}