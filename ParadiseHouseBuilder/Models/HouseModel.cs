using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParadiseHouseBuilder.Models;

public class HouseModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Escolha o tipo do imóvel.")]
    public string Type { get; set; } = "casa";

    [Required(ErrorMessage = "Escolha entre compra e aluguel.")]
    public string TransactionType { get; set; } = "compra";

    [Required(ErrorMessage = "Informe o endereço.")]
    public string Address { get; set; } = string.Empty;

    public decimal Price { get; set; }

    [Range(1, 10, ErrorMessage = "O número de quartos deve ficar entre 1 e 10.")]
    public int Bedrooms { get; set; } = 1;

    [Range(1, 10, ErrorMessage = "O número de banheiros deve ficar entre 1 e 10.")]
    public int Bathrooms { get; set; } = 1;

    [Range(0, 5, ErrorMessage = "O número de vagas deve ficar entre 0 e 5.")]
    public int ParkingSpaces { get; set; }

    [Range(10, 1000, ErrorMessage = "A área deve ficar entre 10 e 1000 m².")]
    public double SquareFeet { get; set; } = 50;

    public List<ProductModel> Products { get; set; } = new();

    [NotMapped]
    public bool IsRent => string.Equals(TransactionType, "aluguel", StringComparison.OrdinalIgnoreCase);
}
