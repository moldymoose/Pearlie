using Pearlie.DTOs;
using Pearlie.Models;

namespace Pearlie.Interfaces;

public interface INerProviderService
{
    List<Provider> Search(NerSearchRequest request);
}
