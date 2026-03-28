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

        [Fact]
        public void GetProviders_EmptyState_ReturnsAllProviders()
        {
            var db = CreateMockContext();

            db.Providers.Add(new Provider(1, "111", "INDIVIDUAL",
                new Name("A", "B", ""),
                new List<Address> { new Address("1 Main St", "Atlanta", "GA", "30301", "4045550000") },
                new List<string>()));

            db.Providers.Add(new Provider(2, "222", "INDIVIDUAL",
                new Name("C", "D", ""),
                new List<Address> { new Address("2 Oak Ave", "Miami", "FL", "33101", "3055550000") },
                new List<string>()));

            db.SaveChanges();

            var service = new ProviderService(db);
            var result = service.GetProviders(new ProviderSearchRequest { State = "" });

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void GetProviders_NoMatch_ReturnsEmpty()
        {
            var db = CreateMockContext();

            db.Providers.Add(new Provider(1, "111", "INDIVIDUAL",
                new Name("A", "B", ""),
                new List<Address> { new Address("1 Main St", "Atlanta", "GA", "30301", "4045550000") },
                new List<string>()));

            db.SaveChanges();

            var service = new ProviderService(db);
            var result = service.GetProviders(new ProviderSearchRequest { State = "TX" });

            Assert.Empty(result);
        }

        [Fact]
        public void GetProviders_MultipleProvidersInState_ReturnsAll()
        {
            var db = CreateMockContext();

            db.Providers.Add(new Provider(1, "111", "INDIVIDUAL",
                new Name("A", "B", ""),
                new List<Address> { new Address("1 Main St", "Orlando", "FL", "32801", "4075550000") },
                new List<string>()));

            db.Providers.Add(new Provider(2, "222", "INDIVIDUAL",
                new Name("C", "D", ""),
                new List<Address> { new Address("2 Oak Ave", "Miami", "FL", "33101", "3055550000") },
                new List<string>()));

            db.Providers.Add(new Provider(3, "333", "INDIVIDUAL",
                new Name("E", "F", ""),
                new List<Address> { new Address("3 Pine Rd", "Atlanta", "GA", "30301", "4045550000") },
                new List<string>()));

            db.SaveChanges();

            var service = new ProviderService(db);
            var result = service.GetProviders(new ProviderSearchRequest { State = "FL" });

            Assert.Equal(2, result.Count);
            Assert.All(result, p => Assert.Contains(p.Addresses, a => a.State == "FL"));
        }
    }
}