using CarsCS.Data;
using CarsCS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace CarsCS.Controllers
{
    public class PredictionHistoryController : Controller
    {
        private readonly ApplicationDbContext _db;

        public PredictionHistoryController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? search, string? sort)
        {
            var q = _db.PredictionHistories.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                q = q.Where(x =>
                    x.Manufacturer.Contains(search) ||
                    x.Model.Contains(search) ||
                    x.Category.Contains(search) ||
                    x.FuelType.Contains(search));
            }

            q = sort switch
            {
                "date_asc" => q.OrderBy(x => x.CreatedAt),
                "price_asc" => q.OrderBy(x => x.PredictedPrice),
                "price_desc" => q.OrderByDescending(x => x.PredictedPrice),
                _ => q.OrderByDescending(x => x.CreatedAt) // date_desc default
            };

            var vm = new PredictionHistoryListVm
            {
                Search = search,
                Sort = sort,
                Items = await q.Take(500).ToListAsync()
            };

            return View(vm);
        }
    }
}
