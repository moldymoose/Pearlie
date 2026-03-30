using System.Reflection.Metadata.Ecma335;
using Pearlie.Models;
using Pearlie.Data;
using Pearlie.Services;
using Microsoft.EntityFrameworkCore;
using Pearlie.DTOs;
using Moq;
using Pearlie.Interfaces;

namespace Pearlie.Tests.Services
{
    public class ProviderServiceTest
    {
        
        // returns in memory db context for testing
        private PearlieDbContext CreateMockContext()
        {
            var options = new DbContextOptionsBuilder<PearlieDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            
            return new PearlieDbContext(options);
        }

        [Fact]
        public async Task GetProviders_WithState_ReturnsFilteredProviders()
        {
            // create mock db using our helper method
            var db = CreateMockContext();

            string npi = "1700562584";
            string type = "INDIVIDUAL";
            Name name = new Name("BAILY", "JORDAN", "AAB");
            List<Address> addresses = new()
            {
                new Address("206 JOHNNY MERCER BLVD", "SAVANNAH", "GA", "31324", "9127563000") { Latitude = 32.0, Longitude = -81.0 },
                new Address("201 BUSINESS PARK DR", "STE 101", "RINCON", "GA", "31326", "9128262273") { Latitude = 32.1, Longitude = -81.1 }
            };
            List<string> specialty = new() {"General Dentist"};

            var provider = new Provider(1, npi, type, name, addresses, specialty);

            // add first provider
            db.Providers.Add(provider);

            name = new Name("JOHN", "MIDDLE", "LASTNAME");
            addresses = new()
            {
                new Address("123 First Rd.", "Jacksonville", "FL", "32223", "9047563000") { Latitude = 30.3, Longitude = -81.6 }
            };
            provider = new Provider(2, npi, type, name, addresses, specialty);
            
            // add second provider (the one we'll query for)
            db.Providers.Add(provider);
            db.SaveChanges();

            var mockGeocoding = new Mock<IGeocodingService>();
            mockGeocoding.Setup(g => g.GeocodeAsync(It.IsAny<string>())).ReturnsAsync((30.3, -81.6)); // Jacksonville location

            var service = new ProviderService(db, mockGeocoding.Object);

            // create mock request with florida address
            var request = new ProviderSearchRequest
            {
                Address = "Jacksonville, FL",
                State = "FL"
            };

            var result = await service.GetProviders(request);

            // Make sure we only have one entry in our result and that its provider ID matches what we expect
            Assert.Single(result);
            Assert.Equal(2, result[0].Provider.Id);
            Assert.Equal("32223", result[0].Zip);
        }

        [Fact]
        public async Task GetProviders_EmptyState_ReturnsAllProviders()
        {
            var db = CreateMockContext();

            db.Providers.Add(new Provider(1, "111", "INDIVIDUAL",
                new Name("A", "B", ""),
                new List<Address> { new Address("1 Main St", "Atlanta", "GA", "30301", "4045550000") { Latitude = 33.7, Longitude = -84.4 } },
                new List<string>()));

            db.Providers.Add(new Provider(2, "222", "INDIVIDUAL",
                new Name("C", "D", ""),
                new List<Address> { new Address("2 Oak Ave", "Miami", "FL", "33101", "3055550000") { Latitude = 25.8, Longitude = -80.2 } },
                new List<string>()));

            db.SaveChanges();

            var mockGeocoding = new Mock<IGeocodingService>();
            mockGeocoding.Setup(g => g.GeocodeAsync(It.IsAny<string>())).ReturnsAsync((30.3, -81.6)); // Jacksonville location

            var service = new ProviderService(db, mockGeocoding.Object);
            var result = await service.GetProviders(new ProviderSearchRequest { Address = "Jacksonville, FL", State = "", Range = 500 });

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetProviders_NoMatch_ReturnsEmpty()
        {
            var db = CreateMockContext();

            db.Providers.Add(new Provider(1, "111", "INDIVIDUAL",
                new Name("A", "B", ""),
                new List<Address> { new Address("1 Main St", "Atlanta", "GA", "30301", "4045550000") { Latitude = 33.7, Longitude = -84.4 } },
                new List<string>()));

            db.SaveChanges();

            var mockGeocoding = new Mock<IGeocodingService>();
            mockGeocoding.Setup(g => g.GeocodeAsync(It.IsAny<string>())).ReturnsAsync((29.7, -95.4)); // Houston location, far from Atlanta

            var service = new ProviderService(db, mockGeocoding.Object);
            var result = await service.GetProviders(new ProviderSearchRequest { Address = "Houston, TX", State = "TX" });

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetProviders_MultipleProvidersInState_ReturnsAll()
        {
            var db = CreateMockContext();

            db.Providers.Add(new Provider(1, "111", "INDIVIDUAL",
                new Name("A", "B", ""),
                new List<Address> { new Address("1 Main St", "Orlando", "FL", "32801", "4075550000") { Latitude = 28.5, Longitude = -81.4 } },
                new List<string>()));

            db.Providers.Add(new Provider(2, "222", "INDIVIDUAL",
                new Name("C", "D", ""),
                new List<Address> { new Address("2 Oak Ave", "Miami", "FL", "33101", "3055550000") { Latitude = 25.8, Longitude = -80.2 } },
                new List<string>()));

            db.Providers.Add(new Provider(3, "333", "INDIVIDUAL",
                new Name("E", "F", ""),
                new List<Address> { new Address("3 Pine Rd", "Atlanta", "GA", "30301", "4045550000") { Latitude = 33.7, Longitude = -84.4 } },
                new List<string>()));

            db.SaveChanges();

            var mockGeocoding = new Mock<IGeocodingService>();
            mockGeocoding.Setup(g => g.GeocodeAsync(It.IsAny<string>())).ReturnsAsync((28.5, -81.4)); // Orlando location

            var service = new ProviderService(db, mockGeocoding.Object);
            var result = await service.GetProviders(new ProviderSearchRequest { Address = "Orlando, FL", State = "FL", Range = 300 });

            Assert.Equal(2, result.Count);
            Assert.All(result, r => Assert.Equal("FL", r.State));
        }
    }
}