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
    public class HuespedesModelsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HuespedesModelsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: HuespedesModels
        public async Task<IActionResult> Index()
        {
            return View(await _context.Huespedes.ToListAsync());
        }

        // GET: HuespedesModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var huespedesModel = await _context.Huespedes
                .FirstOrDefaultAsync(m => m.id == id);
            if (huespedesModel == null)
            {
                return NotFound();
            }

            return View(huespedesModel);
        }

        // GET: HuespedesModels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: HuespedesModels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,Nombre,Apellido,Telefono,Email")] HuespedesModel huespedesModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(huespedesModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(huespedesModel);
        }

        // GET: HuespedesModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var huespedesModel = await _context.Huespedes.FindAsync(id);
            if (huespedesModel == null)
            {
                return NotFound();
            }
            return View(huespedesModel);
        }

        // POST: HuespedesModels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,Nombre,Apellido,Telefono,Email")] HuespedesModel huespedesModel)
        {
            if (id != huespedesModel.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(huespedesModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HuespedesModelExists(huespedesModel.id))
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
            return View(huespedesModel);
        }

        // GET: HuespedesModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var huespedesModel = await _context.Huespedes
                .FirstOrDefaultAsync(m => m.id == id);
            if (huespedesModel == null)
            {
                return NotFound();
            }

            return View(huespedesModel);
        }

        // POST: HuespedesModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var huespedesModel = await _context.Huespedes.FindAsync(id);
            if (huespedesModel != null)
            {
                _context.Huespedes.Remove(huespedesModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HuespedesModelExists(int id)
        {
            return _context.Huespedes.Any(e => e.id == id);
        }
    }
}
