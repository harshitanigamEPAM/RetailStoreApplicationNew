namespace RetailStoreApplication.Models;

public record PartnerProductDto(string Title, double Price, string Description);

public record ProductPairDto(List<string> Products, int Frequency);

public record ProductSalesResult(string Name, bool ConsistentHighSales);

public record CustomerSegmentResult(string CustomerId, string Segment);

public record UniqueProductDto(string ProductId, string ProductName, string Category);
