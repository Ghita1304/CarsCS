using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CarsCS.Models
{
    public class PredictViewModel
    {
        // Dropdown lists
        public IReadOnlyList<string> Manufacturers { get; set; } = new List<string>();
        public IReadOnlyList<string> Models { get; set; } = new List<string>();
        public IReadOnlyList<string> Categories { get; set; } = new List<string>();
        public IReadOnlyList<string> FuelTypes { get; set; } = new List<string>();
        public IReadOnlyList<string> GearBoxTypes { get; set; } = new List<string>();
        public IReadOnlyList<string> DriveWheelsList { get; set; } = new List<string>(); // <-- lista pentru dropdown
        public IReadOnlyList<string> Wheels { get; set; } = new List<string>();
        public IReadOnlyList<string> Colors { get; set; } = new List<string>();

        // Selected values
        [Required] public string? Manufacturer { get; set; }
        [Required] public string? Model { get; set; }
        [Required] public float ProdYear { get; set; }
        [Required] public float Mileage_km { get; set; }
        [Required] public float EngineVolume { get; set; }
        [Required] public string? FuelType { get; set; }
        [Required] public string? Category { get; set; }
        public float Levy { get; set; }

        public string? GearBoxType { get; set; }
        public string? DriveWheels { get; set; }  
        public string? Wheel { get; set; }
        public string? Color { get; set; }

        public float LeatherInterior { get; set; } // 0/1
        public float Cylinders { get; set; }
        public float Doors { get; set; }
        public float Airbags { get; set; }
        public float Turbo { get; set; } // 0/1

        // Output
        public float? PredictedPrice { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
