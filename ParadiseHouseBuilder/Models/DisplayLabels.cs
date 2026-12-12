namespace ParadiseHouseBuilder.Models;

public static class DisplayLabels
{
    public static string HouseType(string? type)
    {
        if (LocalizationStrings.IsEnglish())
        {
            return string.Equals(type, "apartamento", StringComparison.OrdinalIgnoreCase)
                ? LocalizationStrings.T("apartment")
                : LocalizationStrings.T("house");
        }

        return string.Equals(type, "apartamento", StringComparison.OrdinalIgnoreCase)
            ? LocalizationStrings.T("apartment")
            : LocalizationStrings.T("house");
    }

    public static string TransactionType(string? transactionType)
    {
        return string.Equals(transactionType, "aluguel", StringComparison.OrdinalIgnoreCase)
            ? LocalizationStrings.T("rent")
            : LocalizationStrings.T("purchase");
    }

    public static string Place(string? place) => place?.ToLowerInvariant() switch
    {
        "quarto" => LocalizationStrings.T("bedroom"),
        "banheiro" => LocalizationStrings.T("bathroom"),
        "cozinha" => LocalizationStrings.T("kitchen"),
        "sala" => LocalizationStrings.T("livingRoom"),
        _ => place ?? string.Empty
    };
}
