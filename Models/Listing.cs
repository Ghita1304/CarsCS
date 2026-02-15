using System.ComponentModel.DataAnnotations;

namespace CarsCS.Models;

public class Listing
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [Range(0, 10_000_000)]
    public decimal Price { get; set; }

    [DataType(DataType.Date)]
    public DateTime PostedDate { get; set; } = DateTime.Today;

    public int CarId { get; set; }
    public Car? Car { get; set; }

    public int SellerId { get; set; }
    public Seller? Seller { get; set; }
}
