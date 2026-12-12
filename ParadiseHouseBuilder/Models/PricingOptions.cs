namespace ParadiseHouseBuilder.Models;

public class PricingOptions
{
    public const string SectionName = "Pricing";

    public TypePricing Casa { get; set; } = new();
    public TypePricing Apartamento { get; set; } = new();

    public decimal PricePerBedroom { get; set; }
    public decimal PricePerBathroom { get; set; }
    public decimal PricePerParkingSpace { get; set; }

    public decimal RentMonthlyRate { get; set; }
}

public class TypePricing
{
    public decimal BasePrice { get; set; }
    public decimal PricePerSquareMeter { get; set; }
}
