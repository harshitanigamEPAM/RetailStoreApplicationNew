using System.Net.Http.Json;
using System.Text.Json;
using RetailStoreApplication.Services.Interfaces;
using RetailStoreApplication.Models;

namespace RetailStoreApplication.Services.Services;

public class PartnerService(HttpClient httpClient) : IPartnerService
{
    // use the primary-constructor parameter for the instance
    private readonly HttpClient _httpClient = httpClient;

    public async Task<IEnumerable<PartnerProductDto>> GetPartnerProductsAsync(int limit)
    {
        var url = $"https://fakestoreapi.com/products?limit={limit}";

        // Deserialize to JsonElement to avoid unreliable dynamic binding
        var items = await _httpClient.GetFromJsonAsync<JsonElement[]>(url);
        if (items is null) return Enumerable.Empty<PartnerProductDto>();

        return items.Select(item =>
        {
            item.TryGetProperty("title", out var t);
            item.TryGetProperty("price", out var p);
            item.TryGetProperty("description", out var d);

            var title = t.ValueKind == JsonValueKind.String ? t.GetString()! : string.Empty;
            var price = p.ValueKind == JsonValueKind.Number && p.TryGetDouble(out var dbl) ? dbl : 0.0;
            var description = d.ValueKind == JsonValueKind.String ? d.GetString()! : string.Empty;

            return new PartnerProductDto(title, price, description);
        }).ToList();
    }
}

