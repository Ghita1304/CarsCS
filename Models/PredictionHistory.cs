using System;
using System.ComponentModel.DataAnnotations;

namespace CarsCS.Models
{
    public class PredictionHistory
    {
        public int Id { get; set; }

        [Required, StringLength(60)]
        public string Manufacturer { get; set; } = "";

        [Required, StringLength(80)]
        public string Model { get; set; } = "";

        [Required, StringLength(40)]
        public string Category { get; set; } = "";

        [Required, StringLength(40)]
        public string FuelType { get; set; } = "";

        [StringLength(40)]
        public string GearBoxType { get; set; } = "";

        [StringLength(40)]
        public string DriveWheels { get; set; } = "";

        [StringLength(40)]
        public string Wheel { get; set; } = "";

        [StringLength(40)]
        public string Color { get; set; } = "";

        public float ProdYear { get; set; }
        public float Mileage_km { get; set; }
        public float EngineVolume { get; set; }
        public float Levy { get; set; }

        public float LeatherInterior { get; set; } // 0/1
        public float Cylinders { get; set; }
        public float Doors { get; set; }
        public float Airbags { get; set; }
        public float Turbo { get; set; } // 0/1

        public float PredictedPrice { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
