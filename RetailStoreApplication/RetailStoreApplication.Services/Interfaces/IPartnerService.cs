using RetailStoreApplication.Models; // Add this using directive if PartnerProductDto is defined here

namespace RetailStoreApplication.Services.Interfaces;

public interface IPartnerService
{
    Task<IEnumerable<PartnerProductDto>> GetPartnerProductsAsync(int limit);
}
