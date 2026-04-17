using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Pearlie.DTOs;
using Pearlie.Interfaces;

namespace Pearlie.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProvidersController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IProviderService _providerService;

    public ProvidersController(IHttpClientFactory httpClientFactory, IProviderService providerService)
    {
        _httpClientFactory = httpClientFactory;
        _providerService = providerService;
    }

    [HttpPost("search")]
    public async Task<IActionResult> Search([FromBody] NaturalSearchInput input)
    {
        var client = _httpClientFactory.CreateClient("NerService");

        var payload = JsonSerializer.Serialize(new { text = input.Query });
        var content = new StringContent(payload, Encoding.UTF8, "application/json");

        var nerResponse = await client.PostAsync("/extract", content);
        if (!nerResponse.IsSuccessStatusCode)
            return StatusCode(502, "NER service unavailable");

        var json = await nerResponse.Content.ReadAsStringAsync();
        var extracted = JsonSerializer.Deserialize<ProviderSearchRequest>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (extracted == null)
            return BadRequest("Could not parse NER response");

        var results = await _providerService.GetProviders(extracted);
        return Ok(results);
    }
}
public class NaturalSearchInput
{
    public string Query { get; set; } = string.Empty;
}
