using Catalog.API.Models.Base;

namespace Catalog.API.Models;

public class Product : BaseEntity
{

    public Product(string name, string description, decimal price, string? imageUrl = null)
    {
        Name = name;
        Description = description;
        Price = price;
        ImageUrl = imageUrl;
    }
    public Product(){}
    
    
    public string Name { get; set; }
    public string Description { get; set; }
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; } 

    public List<string> Categories { get; set; } = new();
}