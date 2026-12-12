namespace ParadiseHouseBuilder.Models;

public class HouseBuilderViewModel
{
    public HouseModel House { get; set; } = new();

    public PricingOptions Pricing { get; set; } = new();

    public decimal ProductsTotal => House.Products.Sum(p => p.Price * p.StockQuantity);

    public decimal TotalPrice => House.Price + ProductsTotal;
}
