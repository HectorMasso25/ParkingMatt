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
    public class RegistrosController : Controller
    {
        private readonly Context _context;

        public RegistrosController(Context context)
        {
            _context = context;
        }

        // GET: Registros
        public async Task<IActionResult> Index()
        {
              return _context.Registro != null ? 
                          View(await _context.Registro.OrderBy(r => r.Id).ToListAsync()) :
                          Problem("Entity set 'Context.Registro'  is null.");
        }

        // GET: Registros/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Registro == null)
            {
                return NotFound();
            }

            var registro = await _context.Registro
                .FirstOrDefaultAsync(m => m.Id == id);
            if (registro == null)
            {
                return NotFound();
            }

            return View(registro);
        }

        // GET: Registros/Create
        public IActionResult Create()
        {
            ViewData["listVehi"] = _context.Vehiculos.OrderBy(v => v.Placa).ToList();
            ViewData["listProp"] = _context.Empleados.OrderBy(e => e.Cc).ToList();
            ViewData["listCelda"] = _context.Celda
                                    .Where(c => c.Estado == "Disponible")
                                    .OrderBy(c => c.Id)
                                    .ToList();
            return View();
        }

        // POST: Registros/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CcIngreso,VehiculoIngreso,FechaIngreso,HoraIngreso,FechaSalida,HoraSalida,Celda")] Registro registro)
        {
            Celda celda = null;
            if (registro.FechaSalida < registro.FechaIngreso || registro.FechaSalida == DateTime.MinValue) {
                celda = _context.Celda.Where(c => c.Id == registro.Celda).First();
                celda.Estado = "No Disponible";

            }
                                   
            if (ModelState.IsValid)
            {
                _context.Add(registro);
                if (celda != null)
                {
                    _context.Celda.Update(celda);
                }
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(registro);
        }

        // GET: Registros/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Registro == null)
            {
                return NotFound();
            }

            var registro = await _context.Registro.FindAsync(id);
            if (registro == null)
            {
                return NotFound();
            }
            return View(registro);
        }

        // POST: Registros/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CcIngreso,VehiculoIngreso,FechaIngreso,HoraIngreso,FechaSalida,HoraSalida,Celda")] Registro registro)
        {

            if (id != registro.Id)
            {
                return NotFound();
            }
            Celda celda = null;
            if (registro.FechaSalida >= registro.FechaIngreso || registro.HoraSalida != registro.HoraIngreso)
            {
                celda = _context.Celda.Where(c => c.Id == registro.Celda).First();
                celda.Estado = "Disponible";

            }
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(registro);
                    if (celda != null)
                    {
                        _context.Celda.Update(celda);
                    }
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RegistroExists(registro.Id))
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
            return View(registro);
        }

        // GET: Registros/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Registro == null)
            {
                return NotFound();
            }

            var registro = await _context.Registro
                .FirstOrDefaultAsync(m => m.Id == id);
            if (registro == null)
            {
                return NotFound();
            }

            return View(registro);
        }

        // POST: Registros/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Registro == null)
            {
                return Problem("Entity set 'Context.Registro'  is null.");
            }
            var registro = await _context.Registro.FindAsync(id);
            if (registro != null)
            {
                _context.Registro.Remove(registro);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RegistroExists(int id)
        {
          return (_context.Registro?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
