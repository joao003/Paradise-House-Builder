using System.Diagnostics;
using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ParadiseHouseBuilder.Data;
using ParadiseHouseBuilder.Models;
using ParadiseHouseBuilder.Services;

namespace ParadiseHouseBuilder.Controllers;

public class HomeController : Controller
{
    private static readonly string[] Places = { "quarto", "banheiro", "cozinha", "sala" };

    private readonly AppDbContext _context;
    private readonly HousePriceCalculator _priceCalculator;

    public HomeController(AppDbContext context, HousePriceCalculator priceCalculator)
    {
        _context = context;
        _priceCalculator = priceCalculator;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? id)
    {
        HouseModel house;

        if (id is null)
        {
            house = new HouseModel();
            house.Price = _priceCalculator.CalculateHousePrice(house);
        }
        else
        {
            var saved = await LoadHouseAsync(id.Value);

            if (saved is null)
            {
                return NotFound();
            }

            house = saved;
        }

        return View(BuildViewModel(house));
    }

    [HttpGet]
    public async Task<IActionResult> Confirmacao(int id)
    {
        var house = await LoadHouseAsync(id);

        if (house is null)
        {
            return NotFound();
        }

        return View(BuildViewModel(house));
    }

    [HttpGet]
    public async Task<IActionResult> ExportarTxt(int id)
    {
        var house = await LoadHouseAsync(id);

        if (house is null)
        {
            return NotFound();
        }

        var culture = CultureInfo.GetCultureInfo("pt-BR");
        var isApartment = string.Equals(house.Type, "apartamento", StringComparison.OrdinalIgnoreCase);
        var text = new StringBuilder();

        text.AppendLine("PARADISE HOUSE BUILDER");
        text.AppendLine(isApartment ? "Apartamento confirmado!" : "Casa confirmada!");
        text.AppendLine(new string('=', 30));
        text.AppendLine();
        text.AppendLine("DETALHES DO IMÓVEL");
        text.AppendLine($"Tipo: {DisplayLabels.HouseType(house.Type)}");
        text.AppendLine($"Modalidade: {DisplayLabels.TransactionType(house.TransactionType)}");
        text.AppendLine($"Endereço: {house.Address}");
        text.AppendLine($"Número de quartos: {house.Bedrooms}");
        text.AppendLine($"Número de banheiros: {house.Bathrooms}");
        text.AppendLine($"Número de vagas de garagem: {house.ParkingSpaces}");
        text.AppendLine($"Área em metros quadrados: {house.SquareFeet.ToString("0.##", culture)} m²");

        if (house.IsRent)
        {
            text.AppendLine($"Aluguel mensal: {house.Price.ToString("C", culture)}/mês");
        }
        else
        {
            text.AppendLine($"Preço {(isApartment ? "do Apartamento" : "da Casa")}: {house.Price.ToString("C", culture)}");
        }

        text.AppendLine();
        text.AppendLine($"PRODUTOS {(isApartment ? "NO APARTAMENTO" : "NA CASA")}");

        var productGroups = house.Products
            .GroupBy(p => p.Place)
            .OrderBy(g => Array.IndexOf(Places, g.Key) is var index && index >= 0 ? index : Places.Length)
            .ToList();

        if (productGroups.Count == 0)
        {
            text.AppendLine("Nenhum produto foi adicionado.");
        }
        else
        {
            foreach (var group in productGroups)
            {
                text.AppendLine();
                text.AppendLine(DisplayLabels.Place(group.Key));

                foreach (var product in group)
                {
                    text.AppendLine($"- {product.Name}");
                    text.AppendLine($"  {product.StockQuantity} × {product.Price.ToString("C", culture)} = {(product.Price * product.StockQuantity).ToString("C", culture)}");

                    if (!string.IsNullOrWhiteSpace(product.Description))
                    {
                        text.AppendLine($"  {product.Description.Trim()}");
                    }
                }
            }
        }

        var productsTotal = house.Products.Sum(p => p.Price * p.StockQuantity);
        text.AppendLine();
        text.AppendLine($"Total em produtos: {productsTotal.ToString("C", culture)}");
        text.AppendLine($"Preço Total: {(house.Price + productsTotal).ToString("C", culture)}");

        if (house.IsRent)
        {
            text.AppendLine("Observação: 1º mês de aluguel + produtos");
        }

        var fileName = isApartment
            ? $"apartamento-confirmado-{house.Id}.txt"
            : $"casa-confirmada-{house.Id}.txt";

        return File(Encoding.UTF8.GetBytes(text.ToString()), "text/plain; charset=utf-8", fileName);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index([Bind(Prefix = "House")] HouseModel house)
    {
        if (!HousePriceCalculator.IsValidType(house.Type))
        {
            ModelState.AddModelError("House.Type", "Tipo de imóvel inválido.");
        }

        if (!HousePriceCalculator.IsValidTransactionType(house.TransactionType))
        {
            ModelState.AddModelError("House.TransactionType", "Escolha entre compra e aluguel.");
        }

        for (var i = 0; i < house.Products.Count; i++)
        {
            if (!Places.Contains(house.Products[i].Place))
            {
                ModelState.AddModelError($"House.Products[{i}].Place", "Tipo de lugar inválido.");
            }
        }

        house.Price = _priceCalculator.CalculateHousePrice(house);

        if (!ModelState.IsValid)
        {
            return View(BuildViewModel(house));
        }

        var products = house.Products.Select(p => new ProductModel
        {
            Name = p.Name.Trim(),
            Description = (p.Description ?? string.Empty).Trim(),
            Price = p.Price,
            StockQuantity = p.StockQuantity,
            Place = p.Place
        }).ToList();

        HouseModel toSave;

        if (house.Id == 0)
        {
            toSave = new HouseModel { Products = products };
            _context.Houses.Add(toSave);
        }
        else
        {
            var existing = await _context.Houses
                .Include(h => h.Products)
                .FirstOrDefaultAsync(h => h.Id == house.Id);

            if (existing is null)
            {
                return NotFound();
            }

            _context.Products.RemoveRange(existing.Products.ToList());
            existing.Products.AddRange(products);
            toSave = existing;
        }

        toSave.Type = house.Type.ToLowerInvariant();
        toSave.TransactionType = house.TransactionType.ToLowerInvariant();
        toSave.Address = house.Address.Trim();
        toSave.Bedrooms = house.Bedrooms;
        toSave.Bathrooms = house.Bathrooms;
        toSave.ParkingSpaces = house.ParkingSpaces;
        toSave.SquareFeet = house.SquareFeet;
        toSave.Price = house.Price;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Confirmacao), new { id = toSave.Id });
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private async Task<HouseModel?> LoadHouseAsync(int id)
    {
        var house = await _context.Houses
            .AsNoTracking()
            .Include(h => h.Products.OrderBy(p => p.Id))
            .FirstOrDefaultAsync(h => h.Id == id);

        if (house is not null && !HousePriceCalculator.IsValidTransactionType(house.TransactionType))
        {
            house.TransactionType = "compra";
        }

        return house;
    }

    private HouseBuilderViewModel BuildViewModel(HouseModel house) => new()
    {
        House = house,
        Pricing = _priceCalculator.Pricing
    };
}
