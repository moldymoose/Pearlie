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
    public void SearchProviders_ReturnsOk_WithResults()
    {
        var providers = new List<Provider>
        {
            new Provider(1, "111", "INDIVIDUAL",
                new Name("A", "B", ""),
                new List<Address> { new Address("1 Main St", "Miami", "FL", "33101", "3055550000") },
                new List<string> { "General Dentist" })
        };

        _mockService
            .Setup(s => s.GetProviders(It.IsAny<ProviderSearchRequest>()))
            .Returns(providers);

        var result = _controller.SearchProviders(new ProviderSearchRequest { State = "FL" });

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(providers, ok.Value);
    }

    [Fact]
    public void SearchProviders_ReturnsOk_WithEmptyList()
    {
        _mockService
            .Setup(s => s.GetProviders(It.IsAny<ProviderSearchRequest>()))
            .Returns(new List<Provider>());

        var result = _controller.SearchProviders(new ProviderSearchRequest { State = "TX" });

        var ok = Assert.IsType<OkObjectResult>(result);
        var value = Assert.IsType<List<Provider>>(ok.Value);
        Assert.Empty(value);
    }
}
