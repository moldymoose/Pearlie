using System.Reflection.Metadata.Ecma335;
using Pearlie.Models;
using Pearlie.Data;
using Pearlie.Services;
using Microsoft.EntityFrameworkCore;
using Pearlie.DTOs;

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
        public void TestServiceInterface()
        {
            // create mock db using our helper method
            var db = CreateMockContext();

            string npi = "1700562584";
            string type = "INDIVIDUAL";
            Name name = new Name("BAILY", "JORDAN", "AAB");
            List<Address> addresses = new()
            {
                new Address("206 JOHNNY MERCER BLVD", "SAVANNAH", "GA", "31324", "9127563000"),
                new Address("201 BUSINESS PARK DR", "STE 101", "RINCON", "GA", "31326", "9128262273")
            };
            List<string> specialty = new() {"General Dentist"};

            var provider = new Provider(1, npi, type, name, addresses, specialty);

            // add first provider
            db.Providers.Add(provider);

            name = new Name("JOHN", "MIDDLE", "LASTNAME");
            addresses = new()
            {
                new Address("123 First Rd.", "Jacksonville", "FL", "32223", "9047563000"),
            };
            provider = new Provider(2, npi, type, name, addresses, specialty);
            
            // add second provider (the one we'll query for)
            db.Providers.Add(provider);
            db.SaveChanges();

            var service = new ProviderService(db);

            // create mock request with florida state
            var request = new ProviderSearchRequest
            {
                State = "FL"
            };

            var result = service.GetProviders(request);

            // Make sure we only have one entry in our result and that its ID/zip code matches what we expect
            Assert.Single(result);
            Assert.Equal(2, result[0].Id);
            Assert.Single(result[0].Addresses);
            Assert.Equal("32223", result[0].Addresses[0].Zip);
        }
    }
}