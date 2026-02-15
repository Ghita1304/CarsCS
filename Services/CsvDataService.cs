using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace CarsCS.Services
{
    public class CsvDataService : ICsvDataService
    {
        private readonly string _csvPath;

        public CsvDataService(IWebHostEnvironment env)
        {
            _csvPath = Path.Combine(env.ContentRootPath, "Data", "DataFiles", "car_price_clean.csv");
        }

        private async Task<IReadOnlyList<string>> GetDistinctAsync(int columnIndex)
        {
            if (!File.Exists(_csvPath))
                return Array.Empty<string>();

            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            using var fs = new FileStream(_csvPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var sr = new StreamReader(fs);

            // Header
            var header = await sr.ReadLineAsync();
            if (header == null) return Array.Empty<string>();

            while (!sr.EndOfStream)
            {
                var line = await sr.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(',');
                if (parts.Length <= columnIndex) continue;

                var value = parts[columnIndex].Trim();
                if (!string.IsNullOrWhiteSpace(value))
                    set.Add(value);
            }

            return set.OrderBy(x => x).ToList();
        }

        public Task<IReadOnlyList<string>> GetManufacturersAsync() => GetDistinctAsync(2);
        public Task<IReadOnlyList<string>> GetModelsAsync() => GetDistinctAsync(3);
        public Task<IReadOnlyList<string>> GetCategoriesAsync() => GetDistinctAsync(5);
        public Task<IReadOnlyList<string>> GetFuelTypesAsync() => GetDistinctAsync(7);
        public Task<IReadOnlyList<string>> GetGearBoxTypesAsync() => GetDistinctAsync(9);
        public Task<IReadOnlyList<string>> GetDriveWheelsAsync() => GetDistinctAsync(10);
        public Task<IReadOnlyList<string>> GetWheelsAsync() => GetDistinctAsync(12);
        public Task<IReadOnlyList<string>> GetColorsAsync() => GetDistinctAsync(13);
    }
}
