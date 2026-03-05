using Pearlie.Models;
using Pearlie.Services;

namespace Pearlie.Tests.Services
{
    public class ProviderServiceTest
    {
        
        [Fact]
        public void TestServiceInterface()
        {
            var service = new ProviderService();
            var providers = service.GetProviders();

            // For intial iteration we may want to assert not empty,
            // but bad queries could lead to empty lists in future iterations,
            // so asserting not null will probably be more useful
            Assert.NotNull(providers);
            Assert.NotEmpty(providers);
        }
    }
}