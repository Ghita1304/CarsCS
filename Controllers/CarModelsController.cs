using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

using CarsCS.Data;
using CarsCS.Models;

namespace CarsCS.Controllers
{
    public class CarModelsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CarModelsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: CarModels
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.CarModels
                .Include(c => c.Brand);

            return View(await applicationDbContext.AsNoTracking().ToListAsync());
        }

        // GET: CarModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var carModel = await _context.CarModels
                .Include(c => c.Brand)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (carModel == null) return NotFound();

            return View(carModel);
        }

        // GET: CarModels/Create
        public async Task<IActionResult> Create()
        {
            await PopulateBrandsAsync();
            return View();
        }

        // POST: CarModels/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,BrandId")] CarModel carModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(carModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await PopulateBrandsAsync(carModel.BrandId);
            return View(carModel);
        }

        // GET: CarModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var carModel = await _context.CarModels.FindAsync(id);
            if (carModel == null) return NotFound();

            await PopulateBrandsAsync(carModel.BrandId);
            return View(carModel);
        }

        // POST: CarModels/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,BrandId")] CarModel carModel)
        {
            if (id != carModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(carModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CarModelExists(carModel.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            await PopulateBrandsAsync(carModel.BrandId);
            return View(carModel);
        }

        // GET: CarModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var carModel = await _context.CarModels
                .Include(c => c.Brand)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (carModel == null) return NotFound();

            return View(carModel);
        }

        // POST: CarModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var carModel = await _context.CarModels.FindAsync(id);
            if (carModel != null)
            {
                _context.CarModels.Remove(carModel);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool CarModelExists(int id)
        {
            return _context.CarModels.Any(e => e.Id == id);
        }

        private async Task PopulateBrandsAsync(int? selectedBrandId = null)
        {
            var brands = await _context.Brands
                .AsNoTracking()
                .OrderBy(b => b.Name)
                .ToListAsync();

            ViewData["BrandId"] = new SelectList(brands, "Id", "Name", selectedBrandId);
        }
    }
}
