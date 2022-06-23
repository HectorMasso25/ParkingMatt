using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ParkingMatt.Models;

namespace ParkingMatt.Controllers
{
    public class CeldasController : Controller
    {
        private readonly Context _context;

        public CeldasController(Context context)
        {
            _context = context;
        }

        // GET: Celdas
        public async Task<IActionResult> Index()
        {
              return _context.Celda != null ? 
                          View(await _context.Celda.OrderBy(c => c.Id).ToListAsync()) :
                          Problem("Entity set 'Conexion.Celda'  is null.");
        }

        // GET: Celdas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Celda == null)
            {
                return NotFound();
            }

            var celda = await _context.Celda
                .FirstOrDefaultAsync(m => m.Id == id);
            if (celda == null)
            {
                return NotFound();
            }

            return View(celda);
        }

        // GET: Celdas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Celdas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Estado")] Celda celda)
        {
            if (ModelState.IsValid)
            {
                _context.Add(celda);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(celda);
        }

        // GET: Celdas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Celda == null)
            {
                return NotFound();
            }

            var celda = await _context.Celda.FindAsync(id);
            if (celda == null)
            {
                return NotFound();
            }
            return View(celda);
        }

        // POST: Celdas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Estado")] Celda celda)
        {
            if (id != celda.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(celda);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CeldaExists(celda.Id))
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
            return View(celda);
        }

        // GET: Celdas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Celda == null)
            {
                return NotFound();
            }

            var celda = await _context.Celda
                .FirstOrDefaultAsync(m => m.Id == id);
            if (celda == null)
            {
                return NotFound();
            }

            return View(celda);
        }

        // POST: Celdas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Celda == null)
            {
                return Problem("Entity set 'Conexion.Celda'  is null.");
            }
            var celda = await _context.Celda.FindAsync(id);
            if (celda != null)
            {
                _context.Celda.Remove(celda);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CeldaExists(int id)
        {
          return (_context.Celda?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
