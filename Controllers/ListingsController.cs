using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

using CarsCS.Data;
using CarsCS.Models;

namespace CarsCS.Controllers
{
    public class ListingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ListingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            int? brandId,
            int? carModelId,
            string? fuel,
            int? sellerId,
            int? yearFrom,
            int? yearTo,
            decimal? priceMin,
            decimal? priceMax,
            string sort = "date_desc")
        {
            var query = _context.Listings
                .Include(l => l.Seller!)
                .Include(l => l.Car!)
                    .ThenInclude(c => c.CarModel!)
                        .ThenInclude(m => m.Brand!)
                .AsQueryable();

            if (brandId.HasValue)
                query = query.Where(l => l.Car!.CarModel!.BrandId == brandId.Value);

            if (carModelId.HasValue)
                query = query.Where(l => l.Car!.CarModelId == carModelId.Value);

            if (!string.IsNullOrWhiteSpace(fuel))
                query = query.Where(l => l.Car!.Fuel == fuel);

            if (sellerId.HasValue)
                query = query.Where(l => l.SellerId == sellerId.Value);

            if (yearFrom.HasValue)
                query = query.Where(l => l.Car!.Year >= yearFrom.Value);

            if (yearTo.HasValue)
                query = query.Where(l => l.Car!.Year <= yearTo.Value);

            if (priceMin.HasValue)
                query = query.Where(l => l.Price >= priceMin.Value);

            if (priceMax.HasValue)
                query = query.Where(l => l.Price <= priceMax.Value);

            query = sort switch
            {
                "price_asc" => query.OrderBy(l => l.Price),
                "price_desc" => query.OrderByDescending(l => l.Price),
                "year_asc" => query.OrderBy(l => l.Car!.Year),
                "year_desc" => query.OrderByDescending(l => l.Car!.Year),
                "km_asc" => query.OrderBy(l => l.Car!.MileageKm),
                "km_desc" => query.OrderByDescending(l => l.Car!.MileageKm),
                "date_asc" => query.OrderBy(l => l.PostedDate),
                _ => query.OrderByDescending(l => l.PostedDate),
            };

            var brands = await _context.Brands.AsNoTracking().OrderBy(b => b.Name).ToListAsync();
            ViewBag.BrandId = new SelectList(brands, "Id", "Name", brandId);

            var modelsQuery = _context.CarModels.AsNoTracking().AsQueryable();
            if (brandId.HasValue)
                modelsQuery = modelsQuery.Where(m => m.BrandId == brandId.Value);
            var models = await modelsQuery.OrderBy(m => m.Name).ToListAsync();
            ViewBag.CarModelId = new SelectList(models, "Id", "Name", carModelId);

            var fuels = await _context.Cars.AsNoTracking()
                .Select(c => c.Fuel)
                .Distinct()
                .OrderBy(f => f)
                .ToListAsync();
            ViewBag.Fuel = new SelectList(fuels, fuel);

            var sellers = await _context.Sellers.AsNoTracking().OrderBy(s => s.FullName).ToListAsync();
            ViewBag.SellerId = new SelectList(sellers, "Id", "FullName", sellerId);

            ViewBag.YearFrom = yearFrom;
            ViewBag.YearTo = yearTo;
            ViewBag.PriceMin = priceMin;
            ViewBag.PriceMax = priceMax;
            ViewBag.Sort = sort;

            return View(await query.AsNoTracking().ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var listing = await _context.Listings
                .Include(l => l.Seller!)
                .Include(l => l.Car!)
                    .ThenInclude(c => c.CarModel!)
                        .ThenInclude(m => m.Brand!)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (listing == null) return NotFound();

            return View(listing);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateCreateEditDropdownsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Price,PostedDate,CarId,SellerId")] Listing listing)
        {
            if (ModelState.IsValid)
            {
                _context.Add(listing);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await PopulateCreateEditDropdownsAsync(listing.CarId, listing.SellerId);
            return View(listing);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var listing = await _context.Listings.FindAsync(id);
            if (listing == null) return NotFound();

            await PopulateCreateEditDropdownsAsync(listing.CarId, listing.SellerId);
            return View(listing);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Price,PostedDate,CarId,SellerId")] Listing listing)
        {
            if (id != listing.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(listing);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ListingExists(listing.Id)) return NotFound();
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            await PopulateCreateEditDropdownsAsync(listing.CarId, listing.SellerId);
            return View(listing);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var listing = await _context.Listings
                .Include(l => l.Seller!)
                .Include(l => l.Car!)
                    .ThenInclude(c => c.CarModel!)
                        .ThenInclude(m => m.Brand!)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (listing == null) return NotFound();

            return View(listing);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var listing = await _context.Listings.FindAsync(id);
            if (listing != null)
            {
                _context.Listings.Remove(listing);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ListingExists(int id) => _context.Listings.Any(e => e.Id == id);

        private async Task PopulateCreateEditDropdownsAsync(int? selectedCarId = null, int? selectedSellerId = null)
        {
            var cars = await _context.Cars
                .Include(c => c.CarModel!)
                    .ThenInclude(m => m.Brand!)
                .AsNoTracking()
                .OrderByDescending(c => c.Year)
                .ToListAsync();

            var carItems = cars.Select(c => new
            {
                c.Id,
                Text = $"{c.CarModel!.Brand!.Name} {c.CarModel.Name} | {c.Year} | {c.MileageKm} km | {c.Fuel}"
            }).ToList();

            ViewData["CarId"] = new SelectList(carItems, "Id", "Text", selectedCarId);

            var sellers = await _context.Sellers
                .AsNoTracking()
                .OrderBy(s => s.FullName)
                .ToListAsync();

            ViewData["SellerId"] = new SelectList(sellers, "Id", "FullName", selectedSellerId);
        }
    }
}
