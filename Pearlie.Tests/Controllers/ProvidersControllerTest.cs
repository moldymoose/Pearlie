using Microsoft.AspNetCore.Mvc;
using Moq;
using Pearlie.DTOs;
using Pearlie.Interfaces;
using Pearlie.Models;

namespace Pearlie.Tests.Controllers;

public class ProvidersControllerTest
{
    private readonly Mock<IProviderService> _mockService;
    private readonly ProvidersController _controller;

    public ProvidersControllerTest()
    {
        _mockService = new Mock<IProviderService>();
        _controller = new ProvidersController(_mockService.Object);
    }

    [Fact]
    public async Task SearchProviders_ReturnsOk_WithResults()
    {
        var addressResults = new List<AddressResultDTO>
        {
            new AddressResultDTO
            {
                Id = 1,
                Address_1 = "1 Main St",
                City = "Miami",
                State = "FL",
                Zip = "33101",
                Phone = "3055550000",
                Distance = 0,
                Provider = new ProviderDTO { Id = 1, Npi = "111", Type = "INDIVIDUAL", Name = new Name("A", "B", "") }
            }
        };

        _mockService
            .Setup(s => s.GetProviders(It.IsAny<ProviderSearchRequest>()))
            .ReturnsAsync(addressResults);

        var result = await _controller.SearchProviders(new ProviderSearchRequest { Address = "test", State = "FL" });

        var ok = Assert.IsType<OkObjectResult>(result);
        var returnedResults = Assert.IsType<List<AddressResultDTO>>(ok.Value);
        Assert.Single(returnedResults);
        Assert.Equal("Miami", returnedResults[0].City);
    }

    [Fact]
    public async Task SearchProviders_ReturnsOk_WithEmptyList()
    {
        _mockService
            .Setup(s => s.GetProviders(It.IsAny<ProviderSearchRequest>()))
            .ReturnsAsync(new List<AddressResultDTO>());

        var result = await _controller.SearchProviders(new ProviderSearchRequest { Address = "test", State = "TX" });

        var ok = Assert.IsType<OkObjectResult>(result);
        var value = Assert.IsType<List<AddressResultDTO>>(ok.Value);
        Assert.Empty(value);
    }
}
