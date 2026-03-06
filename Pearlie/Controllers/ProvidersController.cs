using Microsoft.AspNetCore.Mvc;
using Pearlie.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class ProvidersController : ControllerBase
{
    private readonly IProviderService _providerService;

    public ProvidersController(IProviderService providerService)
    {
        _providerService = providerService;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var providers = _providerService.GetProviders("query");
        // Ok returns an HTTP 200 status code with the providers object in the body
        return Ok(providers);
    }
}