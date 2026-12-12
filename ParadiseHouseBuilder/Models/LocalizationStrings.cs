using System.Globalization;

namespace ParadiseHouseBuilder.Models;

public static class LocalizationStrings
{
    private static readonly IReadOnlyDictionary<string, string[]> Texts =
        new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            ["title"] = ["Paradise Home Builder", "Paradise Home Builder"],
            ["createHouse"] = ["Crie uma casa", "Build a house"],
            ["house"] = ["Casa", "House"],
            ["apartment"] = ["Apartamento", "Apartment"],
            ["type"] = ["Tipo:", "Type:"],
            ["modality"] = ["Modalidade:", "Transaction:"],
            ["purchase"] = ["Compra", "Purchase"],
            ["rent"] = ["Aluguel", "Rent"],
            ["address"] = ["Endereço:", "Address:"],
            ["bedrooms"] = ["Número de quartos", "Number of bedrooms"],
            ["bathrooms"] = ["Número de banheiros", "Number of bathrooms"],
            ["parking"] = ["Número de vagas de garagem", "Number of parking spaces"],
            ["area"] = ["Área em metros quadrados", "Area in square meters"],
            ["monthlyRent"] = ["Aluguel mensal:", "Monthly rent:"],
            ["housePrice"] = ["Preço da Casa:", "House price:"],
            ["apartmentPrice"] = ["Preço do Apartamento:", "Apartment price:"],
            ["addProducts"] = ["Adicione os produtos para sua casa", "Add products to your house"],
            ["addProduct"] = ["Adicionar Produto", "Add Product"],
            ["productsAdded"] = ["Produtos adicionados", "Added products"],
            ["productsEmpty"] = ["Nenhum produto adicionado ainda.", "No products added yet."],
            ["productsTotal"] = ["Total em produtos:", "Products total:"],
            ["totalPrice"] = ["Preço Total:", "Total Price:"],
            ["confirmHouse"] = ["Confirmar Casa", "Confirm House"],
            ["rentHint"] = ["1º mês de aluguel + produtos", "1st month's rent + products"],
            ["productDetails"] = ["Preencha os detalhes do produto que deseja adicionar à sua casa.", "Fill in the details of the product you want to add to your house."],
            ["productName"] = ["Nome do Produto:", "Product Name:"],
            ["productDescription"] = ["Descrição (opcional):", "Description (optional):"],
            ["quantity"] = ["Quantidade:", "Quantity:"],
            ["unitPrice"] = ["Preço unitário (R$):", "Unit price (R$):"],
            ["placeType"] = ["Tipo de Lugar:", "Place Type:"],
            ["bedroom"] = ["Quarto", "Bedroom"],
            ["bathroom"] = ["Banheiro", "Bathroom"],
            ["kitchen"] = ["Cozinha", "Kitchen"],
            ["livingRoom"] = ["Sala", "Living Room"],
            ["cancel"] = ["Cancelar", "Cancel"],
            ["close"] = ["Fechar", "Close"],
            ["remove"] = ["Remover", "Remove"],
            ["language"] = ["Idioma:", "Language:"],
            ["languageAria"] = ["Selecionar idioma", "Select language"],
            ["currency"] = ["Moeda:", "Currency:"],
            ["currencyAria"] = ["Selecionar moeda", "Select currency"],
            ["houseConfirmed"] = ["Casa confirmada!", "House confirmed!"],
            ["apartmentConfirmed"] = ["Apartamento confirmado!", "Apartment confirmed!"],
            ["saved"] = ["Seu imóvel foi salvo. Confira os detalhes abaixo.", "Your property has been saved. Review the details below."],
            ["productsInHouse"] = ["Produtos na casa", "Products in the house"],
            ["productsInApartment"] = ["Produtos no apartamento", "Products in the apartment"],
            ["productsInHouse"] = ["Produtos na casa", "Products in the house"],
            ["noProducts"] = ["Nenhum produto foi adicionado.", "No products were added."],
            ["edit"] = ["Editar imóvel", "Edit property"],
            ["createAnother"] = ["Criar outro imóvel", "Create another property"],
            ["saveTxt"] = ["Salvar em TXT", "Save as TXT"],
            ["print"] = ["Imprimir", "Print"],
            ["perMonth"] = ["/mês", "/month"],
            ["perBedroom"] = ["/quarto", "/bedroom"],
            ["perBathroom"] = ["/banheiro", "/bathroom"],
            ["perParking"] = ["/vaga", "/parking space"],
            ["perArea"] = ["/m²", "/m²"]
        };

    public static bool IsEnglish()
    {
        return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("en", StringComparison.OrdinalIgnoreCase);
    }

    public static string T(string key)
    {
        if (!Texts.TryGetValue(key, out var values))
        {
            return key;
        }

        return values[IsEnglish() ? 1 : 0];
    }
}
