using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Hotel.Models;
using hotel01.Data;

namespace hotel01.Controllers
{
    public class HabitacionesModelsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HabitacionesModelsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: HabitacionesModels
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Habitaciones.Include(h => h.HuespedesModel);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: HabitacionesModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var habitacionesModel = await _context.Habitaciones
                .Include(h => h.HuespedesModel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (habitacionesModel == null)
            {
                return NotFound();
            }

            return View(habitacionesModel);
        }

        // GET: HabitacionesModels/Create
        public IActionResult Create()
        {
            ViewData["HuespedesModelId"] = new SelectList(_context.Huespedes, "id", "Apellido");
            return View();
        }

        // POST: HabitacionesModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,tipo,precio,disponible,HuespedesModelId")] HabitacionesModel habitacionesModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(habitacionesModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["HuespedesModelId"] = new SelectList(_context.Huespedes, "id", "Apellido", habitacionesModel.HuespedesModelId);
            return View(habitacionesModel);
        }

        // GET: HabitacionesModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var habitacionesModel = await _context.Habitaciones.FindAsync(id);
            if (habitacionesModel == null)
            {
                return NotFound();
            }
            ViewData["HuespedesModelId"] = new SelectList(_context.Huespedes, "id", "Apellido", habitacionesModel.HuespedesModelId);
            return View(habitacionesModel);
        }

        // POST: HabitacionesModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,tipo,precio,disponible,HuespedesModelId")] HabitacionesModel habitacionesModel)
        {
            if (id != habitacionesModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(habitacionesModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HabitacionesModelExists(habitacionesModel.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["HuespedesModelId"] = new SelectList(_context.Huespedes, "id", "Apellido", habitacionesModel.HuespedesModelId);
            return View(habitacionesModel);
        }

        // GET: HabitacionesModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var habitacionesModel = await _context.Habitaciones
                .Include(h => h.HuespedesModel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (habitacionesModel == null)
            {
                return NotFound();
            }

            return View(habitacionesModel);
        }

        // POST: HabitacionesModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var habitacionesModel = await _context.Habitaciones.FindAsync(id);
            if (habitacionesModel != null)
            {
                _context.Habitaciones.Remove(habitacionesModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HabitacionesModelExists(int id)
        {
            return _context.Habitaciones.Any(e => e.Id == id);
        }
    }
}
