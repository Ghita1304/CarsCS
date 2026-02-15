using CarsCS.Data;
using CarsCS.Models;
using CarsCS.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace CarsCS.Controllers
{
    public class PredictController : Controller
    {
        private readonly ICsvDataService _csv;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ApplicationDbContext _db;

        public PredictController(ICsvDataService csv, IHttpClientFactory httpClientFactory, ApplicationDbContext db)
        {
            _csv = csv;
            _httpClientFactory = httpClientFactory;
            _db = db;
        }

        // -------------------------
        // GET: /Predict
        // -------------------------
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var vm = new PredictViewModel
            {
                Manufacturers = await _csv.GetManufacturersAsync(),
                Models = await _csv.GetModelsAsync(),
                Categories = await _csv.GetCategoriesAsync(),
                FuelTypes = await _csv.GetFuelTypesAsync(),
                GearBoxTypes = await _csv.GetGearBoxTypesAsync(),
                DriveWheelsList = await _csv.GetDriveWheelsAsync(),
                Wheels = await _csv.GetWheelsAsync(),
                Colors = await _csv.GetColorsAsync(),

                // IMPORTANT: nimic selectat
                Manufacturer = null,
                Model = null,
                Category = null,
                FuelType = null,
                GearBoxType = null,
                DriveWheels = null,
                Wheel = null,
                Color = null,

                // valori numerice default (poți lăsa 0)
                ProdYear = 0,
                Mileage_km = 0,
                EngineVolume = 0,
                Levy = 0,
                LeatherInterior = 0,
                Cylinders = 0,
                Doors = 0,
                Airbags = 0,
                Turbo = 0
            };

            return View(vm);
        }

        // DTO request către API
        public class ApiPredictRequest
        {
            public float Levy { get; set; }
            public string Manufacturer { get; set; } = "";
            public string Model { get; set; } = "";
            public float ProdYear { get; set; }
            public string Category { get; set; } = "";
            public float LeatherInterior { get; set; }
            public string FuelType { get; set; } = "";
            public float Cylinders { get; set; }
            public string GearBoxType { get; set; } = "";
            public string DriveWheels { get; set; } = "";
            public float Doors { get; set; }
            public string Wheel { get; set; } = "";
            public string Color { get; set; } = "";
            public float Airbags { get; set; }
            public float LevyMissing { get; set; }
            public float Mileage_km { get; set; }
            public float Turbo { get; set; }
            public float EngineVolume { get; set; }
            public string MakeModel { get; set; } = "";
        }

        // DTO response de la API
        public class ApiPredictResponse
        {
            public float Score { get; set; }
        }

        // -------------------------
        // POST: /Predict
        // -------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(PredictViewModel vm)
        {
            // Reîncarcă listele (ALTIFEL dropdown-urile se golesc după POST)
            vm.Manufacturers = await _csv.GetManufacturersAsync();
            vm.Models = await _csv.GetModelsAsync();
            vm.Categories = await _csv.GetCategoriesAsync();
            vm.FuelTypes = await _csv.GetFuelTypesAsync();
            vm.GearBoxTypes = await _csv.GetGearBoxTypesAsync();
            vm.DriveWheelsList = await _csv.GetDriveWheelsAsync();
            vm.Wheels = await _csv.GetWheelsAsync();
            vm.Colors = await _csv.GetColorsAsync();

            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                var client = _httpClientFactory.CreateClient("PredictionApi");

                var req = new ApiPredictRequest
                {
                    Levy = vm.Levy,
                    Manufacturer = vm.Manufacturer ?? "",
                    Model = vm.Model ?? "",
                    ProdYear = vm.ProdYear,
                    Category = vm.Category ?? "",
                    LeatherInterior = vm.LeatherInterior,
                    FuelType = vm.FuelType ?? "",
                    Cylinders = vm.Cylinders,
                    GearBoxType = vm.GearBoxType ?? "",
                    DriveWheels = vm.DriveWheels ?? "",
                    Doors = vm.Doors,
                    Wheel = vm.Wheel ?? "",
                    Color = vm.Color ?? "",
                    Airbags = vm.Airbags,
                    LevyMissing = 0,
                    Mileage_km = vm.Mileage_km,
                    Turbo = vm.Turbo,
                    EngineVolume = vm.EngineVolume,
                    MakeModel = $"{vm.Manufacturer ?? ""} {vm.Model ?? ""}".Trim()
                };

                // ruta API: /predict  (client.BaseAddress + "predict")
                var resp = await client.PostAsJsonAsync("predict", req);

                if (!resp.IsSuccessStatusCode)
                {
                    vm.ErrorMessage = $"Eroare API: {resp.StatusCode}";
                    return View(vm);
                }

                var data = await resp.Content.ReadFromJsonAsync<ApiPredictResponse>();
                if (data == null)
                {
                    vm.ErrorMessage = "Eroare API: răspuns gol.";
                    return View(vm);
                }

                vm.PredictedPrice = data.Score;

                // Salvare în DB (History)
                var hist = new PredictionHistory
                {
                    Manufacturer = vm.Manufacturer ?? "",
                    Model = vm.Model ?? "",
                    Category = vm.Category ?? "",
                    FuelType = vm.FuelType ?? "",
                    GearBoxType = vm.GearBoxType ?? "",
                    DriveWheels = vm.DriveWheels ?? "",
                    Wheel = vm.Wheel ?? "",
                    Color = vm.Color ?? "",

                    ProdYear = vm.ProdYear,
                    Mileage_km = vm.Mileage_km,
                    EngineVolume = vm.EngineVolume,
                    Levy = vm.Levy,
                    LeatherInterior = vm.LeatherInterior,
                    Cylinders = vm.Cylinders,
                    Doors = vm.Doors,
                    Airbags = vm.Airbags,
                    Turbo = vm.Turbo,

                    PredictedPrice = data.Score,
                    CreatedAt = DateTime.UtcNow
                };

                _db.PredictionHistories.Add(hist);
                await _db.SaveChangesAsync();

                return View(vm);
            }
            catch (Exception ex)
            {
                vm.ErrorMessage = $"Eroare la apelarea API-ului: {ex.Message}";
                return View(vm);
            }
        }
    }
}
