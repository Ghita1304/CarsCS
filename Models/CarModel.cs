using System.ComponentModel.DataAnnotations;
using System.Runtime.ConstrainedExecution;

namespace CarsCS.Models;

public class CarModel
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = string.Empty;

    public int BrandId { get; set; }
    public Brand? Brand { get; set; }

    public ICollection<Car> Cars { get; set; } = new List<Car>();
}
