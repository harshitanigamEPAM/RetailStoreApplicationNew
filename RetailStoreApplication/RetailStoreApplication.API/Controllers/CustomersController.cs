using Microsoft.AspNetCore.Mvc;
using RetailStoreApplication.Services.Interfaces;

namespace RetailStoreApplication.API.Controllers;

[ApiController]
[Route("customers")]
public class CustomersController(IProductAnalysisService service) : ControllerBase
{
    [HttpGet("segment")]
    public IActionResult GetSegments() => Ok(service.GetCustomerSegments());
}
