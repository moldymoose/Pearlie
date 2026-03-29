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
    public async Task<IActionResult> SearchProviders([FromBody] ProviderSearchRequest request)
    {
        var providers = await _providerService.GetProviders(request);
        return Ok(providers);
    }
}