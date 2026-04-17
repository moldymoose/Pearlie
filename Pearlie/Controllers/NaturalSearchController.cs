using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using Pearlie.DTOs;
using Pearlie.Interfaces;

namespace Pearlie.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NaturalSearchController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly INerProviderService _nerProviderService;

    public NaturalSearchController(IHttpClientFactory httpClientFactory, INerProviderService nerProviderService)
    {
        _httpClientFactory = httpClientFactory;
        _nerProviderService = nerProviderService;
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
        var extracted = JsonSerializer.Deserialize<NerSearchRequest>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (extracted == null)
            return BadRequest("Could not parse NER response");

        var results = _nerProviderService.Search(extracted);
        return Ok(results);
    }
}

public class NaturalSearchInput
{
    public string Query { get; set; } = string.Empty;
}
