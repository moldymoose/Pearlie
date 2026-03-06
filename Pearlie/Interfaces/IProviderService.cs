using Pearlie.Models;

namespace Pearlie.Interfaces
{
    // This is the basic interface that will accept queries and return a list of providers
    public interface IProviderService
    {
        List<Provider> GetProviders(string query);
    }
}