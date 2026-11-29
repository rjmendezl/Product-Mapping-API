namespace TechnicalTest.Domain.Entities;

public class PosProduct
{
    // EF Core uses this constructor when materializing entities.
    private PosProduct()
    {
        Id = null!;
        Name = null!;
    }

    // Public constructor for creating a new PosProduct instance.
    public PosProduct(string id, string name, decimal price, bool isActive)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Product ID is required.", nameof(id));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.", nameof(name));

        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");

        Id = id;
        Name = name;
        Price = price;
        IsActive = isActive;
    }

    // Properties with private setters to ensure encapsulation and control over state changes.
    public string Id { get; private set; }

    public string Name { get; private set; }

    public decimal Price { get; private set; }

    public bool IsActive { get; private set; }

    // Methods to update the product's status.
    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}