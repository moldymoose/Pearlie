using Pearlie.Interfaces;
using Pearlie.Models;

namespace Pearlie.Services
{
    public class ProviderService : IProviderService
    {
        public List<Provider> GetProviders()
        {
            return new List<Provider>
            {
                new Provider(1024, "individual", "Dr. Emily Carter", "142 Maple St, Boise, ID", true, "General Dentist"),
                new Provider(3187, "individual", "Dr. Michael Nguyen", "77 Harbor Ave, Portland, ME", true, "Orthodontist"),
                new Provider(4402, "individual", "Dr. Sarah Patel", "915 Desert Bloom Rd, Tucson, AZ", true, "General Dentist"),
                new Provider(5671, "individual", "Dr. Daniel Brooks", "210 Lakeview Dr, Madison, WI", true, "Orthodontist"),
                new Provider(6893, "individual", "Dr. Laura Simmons", "33 Magnolia Ln, Savannah, GA", true, "General Dentist")
            };
        }
    }
}