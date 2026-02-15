using System.ComponentModel.DataAnnotations;

namespace CarsCS.Models;

public class Brand
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = string.Empty;

    public ICollection<CarModel> Models { get; set; } = new List<CarModel>();
}
