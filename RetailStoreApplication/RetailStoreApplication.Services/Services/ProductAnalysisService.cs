using RetailStoreApplication.Models;
using RetailStoreApplication.Services.Interfaces;
using RetailStoreApplication.Data;
using RetailStoreApplication.Data.Entities;

namespace RetailStoreApplication.Services.Services;

public class ProductAnalysisService : IProductAnalysisService
{
    public IEnumerable<ProductPairDto> GetTopProductPairs(int topN)
    {
        return Db.Orders
            .SelectMany(o => GetPairs(o.Products))
            .GroupBy(pair => string.Join("|", pair.OrderBy(x => x)))
            .Select(g => new ProductPairDto(g.First().ToList(), g.Count()))
            .OrderByDescending(x => x.Frequency)
            .Take(topN);
    }

    private static IEnumerable<List<string>> GetPairs(List<Product> products)
    {
        for (int i = 0; i < products.Count; i++)
            for (int j = i + 1; j < products.Count; j++)
                yield return new() { products[i].ProductName, products[j].ProductName };
    }

    public IEnumerable<ProductSalesResult> GetSalesAnalysis()
    {
        return Db.MonthlySales
            .GroupBy(x => x.ProductName)
            .Select(g => new ProductSalesResult(
                g.Key,
                g.All(x => x.QuantitySold > 50)
            ));
    }

    public IEnumerable<CustomerSegmentResult> GetCustomerSegments()
    {
        return Db.Purchases
            .GroupBy(x => x.CustomerId)
            .Select(g =>
            {
                var total = g.Sum(x => x.Amount);
                var segment = total > 10000 ? "Gold"
                           : total >= 5000 ? "Silver"
                           : "Bronze";
                return new CustomerSegmentResult(g.Key, segment);
            });
    }

    public IEnumerable<UniqueProductDto> GetUniqueProductsByYear(int year)
    {
        return Db.Orders
            .Where(o => o.PurchaseTime.Year == year)
            .SelectMany(o => o.Products)
            .GroupBy(p => p.ProductId)
            .Select(g => new UniqueProductDto(g.Key, g.First().ProductName, g.First().Category));
    }
}

