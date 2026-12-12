namespace ParadiseHouseBuilder.Models;

public static class DisplayLabels
{
    public static string HouseType(string? type) =>
        string.Equals(type, "apartamento", StringComparison.OrdinalIgnoreCase) ? "Apartamento" : "Casa";

    public static string TransactionType(string? transactionType) =>
        string.Equals(transactionType, "aluguel", StringComparison.OrdinalIgnoreCase) ? "Aluguel" : "Compra";

    public static string Place(string? place) => place?.ToLowerInvariant() switch
    {
        "quarto" => "Quarto",
        "banheiro" => "Banheiro",
        "cozinha" => "Cozinha",
        "sala" => "Sala",
        _ => place ?? string.Empty
    };
}
