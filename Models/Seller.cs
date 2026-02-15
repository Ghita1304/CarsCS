using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CarsCS.Models;

public class Seller
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string City { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Phone { get; set; }

    public ICollection<Listing> Listings { get; set; } = new List<Listing>();
}
