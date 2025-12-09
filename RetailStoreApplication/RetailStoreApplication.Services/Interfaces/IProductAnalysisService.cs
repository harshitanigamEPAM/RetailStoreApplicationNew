using RetailStoreApplication.Models;

namespace RetailStoreApplication.Services.Interfaces;

public interface IProductAnalysisService
{
    IEnumerable<ProductPairDto> GetTopProductPairs(int topN);
    IEnumerable<ProductSalesResult> GetSalesAnalysis();
    IEnumerable<CustomerSegmentResult> GetCustomerSegments();
    IEnumerable<UniqueProductDto> GetUniqueProductsByYear(int year);
}
