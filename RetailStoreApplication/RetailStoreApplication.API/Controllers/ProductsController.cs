using Microsoft.AspNetCore.Mvc;
using RetailStoreApplication.Services.Interfaces;

namespace RetailStoreApplication.API.Controllers;

[ApiController]
[Route("products")]
public class ProductsController : ControllerBase
{
    private readonly IPartnerService _partnerService;
    private readonly IProductAnalysisService _analysisService;

    public ProductsController(IPartnerService partnerService, IProductAnalysisService analysisService)
    {
        _partnerService = partnerService;
        _analysisService = analysisService;
    }

    [HttpGet("partner")]
    public async Task<IActionResult> GetPartnerProducts([FromQuery] int limit = 5)
        => Ok(await _partnerService.GetPartnerProductsAsync(limit));

    [HttpGet("top-pairs")]
    public IActionResult GetTopPairs([FromQuery] int topN = 5)
        => Ok(_analysisService.GetTopProductPairs(topN));

    [HttpGet("unique")]
    public IActionResult GetUnique([FromQuery] int year)
        => Ok(_analysisService.GetUniqueProductsByYear(year));
}

