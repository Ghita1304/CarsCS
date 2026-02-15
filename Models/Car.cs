using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CarsCS.Models;

public class Car
{
    public int Id { get; set; }

    [Range(1950, 2100)]
    public int Year { get; set; }

    [Range(0, 2_000_000)]
    public int MileageKm { get; set; }

    [Required, StringLength(20)]
    public string Fuel { get; set; } = "Petrol";

    [StringLength(30)]
    public string? Transmission { get; set; }

    public int CarModelId { get; set; }
    public CarModel? CarModel { get; set; }

    public ICollection<Listing> Listings { get; set; } = new List<Listing>();
}
