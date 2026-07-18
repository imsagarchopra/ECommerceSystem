namespace ECommerceSystem.Core.Entities;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }

    // Required for EF Core reflection
    private Product() { }

    public Product(Guid id, string name, string description, decimal price, int stockQuantity)
    {
        if (price < 0) throw new ArgumentException("Price cannot be negative.");
        
        Id = id;
        Name = name;
        Description = description;
        Price = price;
        StockQuantity = stockQuantity;
    }

    public void UpdateStock(int quantity)
    {
        if (StockQuantity + quantity < 0) 
            throw new InvalidOperationException("Insufficient stock available.");
            
        StockQuantity += quantity;
    }
}