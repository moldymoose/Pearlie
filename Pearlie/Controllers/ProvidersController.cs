using Microsoft.AspNetCore.Mvc;
using Pearlie.DTOs;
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

    [HttpPost("search")]
    public IActionResult SearchProviders([FromBody] ProviderSearchRequest request)
    {
        // for now ProviderSearchRequest is justa wrapper for a state
        var providers = _providerService.GetProviders(request);
        return Ok(providers);
    }
}