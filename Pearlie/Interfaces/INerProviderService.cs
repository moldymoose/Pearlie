using Pearlie.DTOs;

namespace Pearlie.Interfaces;

public interface INerProviderService
{
    List<AddressResultDTO> Search(NerSearchRequest request);
}
