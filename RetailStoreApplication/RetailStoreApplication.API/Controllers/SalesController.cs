using Microsoft.AspNetCore.Mvc;
using RetailStoreApplication.Services.Interfaces;

namespace RetailStoreApplication.API.Controllers;

[ApiController]
[Route("sales")]
public class SalesController(IProductAnalysisService service) : ControllerBase
{
    [HttpGet("analyze")]
    public IActionResult AnalyzeSales() => Ok(service.GetSalesAnalysis());
}