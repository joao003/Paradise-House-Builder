using Microsoft.Extensions.Options;
using ParadiseHouseBuilder.Models;

namespace ParadiseHouseBuilder.Services;

public class HousePriceCalculator
{
    public static readonly string[] HouseTypes = { "casa", "apartamento" };
    public static readonly string[] TransactionTypes = { "compra", "aluguel" };

    public HousePriceCalculator(IOptions<PricingOptions> options)
    {
        Pricing = options.Value;
    }

    public PricingOptions Pricing { get; }

    public static bool IsValidType(string? type) =>
        HouseTypes.Contains(type, StringComparer.OrdinalIgnoreCase);

    public static bool IsValidTransactionType(string? transactionType) =>
        TransactionTypes.Contains(transactionType, StringComparer.OrdinalIgnoreCase);

    public decimal CalculateHousePrice(HouseModel house)
    {
        var purchasePrice = CalculatePurchasePrice(house);
        var price = house.IsRent ? purchasePrice * Pricing.RentMonthlyRate : purchasePrice;

        return Math.Round(price, 2, MidpointRounding.AwayFromZero);
    }

    public decimal CalculatePurchasePrice(HouseModel house)
    {
        var typePricing = string.Equals(house.Type, "apartamento", StringComparison.OrdinalIgnoreCase)
            ? Pricing.Apartamento
            : Pricing.Casa;

        var area = double.IsFinite(house.SquareFeet)
            ? (decimal)Math.Clamp(house.SquareFeet, 0, 1_000_000)
            : 0m;

        var price = typePricing.BasePrice
            + area * typePricing.PricePerSquareMeter
            + house.Bedrooms * Pricing.PricePerBedroom
            + house.Bathrooms * Pricing.PricePerBathroom
            + house.ParkingSpaces * Pricing.PricePerParkingSpace;

        return Math.Round(price, 2, MidpointRounding.AwayFromZero);
    }

    public static decimal CalculateProductsTotal(IEnumerable<ProductModel> products) =>
        products.Sum(p => p.Price * p.StockQuantity);
}
