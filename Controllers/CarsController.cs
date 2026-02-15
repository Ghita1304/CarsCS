using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

using CarsCS.Data;
using CarsCS.Models;

namespace CarsCS.Controllers
{
    public class CarsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CarsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var cars = await _context.Cars
                .Include(c => c.CarModel!)
                    .ThenInclude(m => m.Brand!)
                .AsNoTracking()
                .ToListAsync();

            return View(cars);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var car = await _context.Cars
                .Include(c => c.CarModel!)
                    .ThenInclude(m => m.Brand!)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (car == null) return NotFound();

            return View(car);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateCarModelsAsync();
            PopulateFuelAndTransmission();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Year,MileageKm,Fuel,Transmission,CarModelId")] Car car)
        {
            if (ModelState.IsValid)
            {
                _context.Add(car);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await PopulateCarModelsAsync(car.CarModelId);
            PopulateFuelAndTransmission(car.Fuel, car.Transmission);
            return View(car);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var car = await _context.Cars.FindAsync(id);
            if (car == null) return NotFound();

            await PopulateCarModelsAsync(car.CarModelId);
            PopulateFuelAndTransmission(car.Fuel, car.Transmission);
            return View(car);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Year,MileageKm,Fuel,Transmission,CarModelId")] Car car)
        {
            if (id != car.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(car);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CarExists(car.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            await PopulateCarModelsAsync(car.CarModelId);
            PopulateFuelAndTransmission(car.Fuel, car.Transmission);
            return View(car);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var car = await _context.Cars
                .Include(c => c.CarModel!)
                    .ThenInclude(m => m.Brand!)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (car == null) return NotFound();

            return View(car);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car != null)
            {
                _context.Cars.Remove(car);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool CarExists(int id) => _context.Cars.Any(e => e.Id == id);

        private async Task PopulateCarModelsAsync(int? selectedCarModelId = null)
        {
            var models = await _context.CarModels
                .Include(m => m.Brand!)
                .AsNoTracking()
                .OrderBy(m => m.Brand!.Name)
                .ThenBy(m => m.Name)
                .Select(m => new
                {
                    m.Id,
                    Text = $"{m.Brand!.Name} - {m.Name}"
                })
                .ToListAsync();

            ViewData["CarModelId"] = new SelectList(models, "Id", "Text", selectedCarModelId);
        }

        private void PopulateFuelAndTransmission(string? selectedFuel = null, string? selectedTransmission = null)
        {
            var fuelOptions = new[] { "Petrol", "Diesel", "Hybrid", "Electric", "LPG", "CNG" };
            var transmissionOptions = new[] { "Manual", "Automatic", "CVT", "Semi-Automatic" };

            ViewBag.FuelOptions = new SelectList(fuelOptions, selectedFuel);
            ViewBag.TransmissionOptions = new SelectList(transmissionOptions, selectedTransmission);
        }
    }
}
