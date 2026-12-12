using System.ComponentModel.DataAnnotations;

namespace ParadiseHouseBuilder.Models;

public class ProductModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do produto.")]
    public string Name { get; set; } = string.Empty;

    [Required(AllowEmptyStrings = true)]
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 100_000_000, ErrorMessage = "O preço do produto deve ser maior que zero.")]
    public decimal Price { get; set; }

    [Range(1, 1000, ErrorMessage = "A quantidade deve ficar entre 1 e 1000.")]
    public int StockQuantity { get; set; } = 1;

    [Required(ErrorMessage = "Escolha o tipo de lugar.")]
    public string Place { get; set; } = "quarto";

    public int? HouseId { get; set; }
}
