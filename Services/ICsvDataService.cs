using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarsCS.Services
{
    public interface ICsvDataService
    {
        Task<IReadOnlyList<string>> GetManufacturersAsync();
        Task<IReadOnlyList<string>> GetModelsAsync();
        Task<IReadOnlyList<string>> GetCategoriesAsync();
        Task<IReadOnlyList<string>> GetFuelTypesAsync();
        Task<IReadOnlyList<string>> GetGearBoxTypesAsync();
        Task<IReadOnlyList<string>> GetDriveWheelsAsync();
        Task<IReadOnlyList<string>> GetWheelsAsync();
        Task<IReadOnlyList<string>> GetColorsAsync();
    }
}
