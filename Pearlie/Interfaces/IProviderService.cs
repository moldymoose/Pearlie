using Pearlie.DTOs;
using Pearlie.Models;

namespace Pearlie.Interfaces
{
    // This is the basic interface that will accept queries and return a list of providers
    public interface IProviderService
    {
        // queries now take the form of a ProviderSearchRequest object
        public Task<List<AddressResultDTO>> GetProviders(ProviderSearchRequest request);
    }
}