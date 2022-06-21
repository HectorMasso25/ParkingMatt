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
    public class VehiculosController : Controller
    {
        private readonly Context _context;

        public VehiculosController(Context context)
        {
            _context = context;
        }

        // GET: Vehiculos
        public async Task<IActionResult> Index()
        {
            //Buscar como hacerlo mejor y reducir de 3 a 1 consulta
            var empleadoVehiculo = _context.Vehiculos.Join(_context.Empleados,veh => veh.PropietarioId,emp => emp.Cc,(veh,emp) => new { veh,emp }).ToList();
            var tipoVehiculo= _context.Vehiculos.Join(_context.TipoVehiculo, veh => veh.TipoId, tp => tp.Id, (veh, tp) => new { veh, tp }).ToList();
            ViewData["empleadoVehiculos"] = empleadoVehiculo;
            ViewData["tipoVehiculo"] = tipoVehiculo;
            //--------------------------------------------

              return _context.Vehiculos != null ? 
                          View(await _context.Vehiculos.ToListAsync()) :
                          Problem("Entity set 'Conexion.Vehiculos'  is null.");
        }

        // GET: Vehiculos/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null || _context.Vehiculos == null)
            {
                return NotFound();
            }

            var vehiculo = await _context.Vehiculos
                .FirstOrDefaultAsync(m => m.Placa == id);
            if (vehiculo == null)
            {
                return NotFound();
            }
            var v = _context.Vehiculos.Find(id);
            if (v != null) 
            {
                ViewData["Tipo"] = _context.TipoVehiculo.Find(v.TipoId);
                ViewData["Prop"] = _context.Empleados.Find(v.PropietarioId);
            }
            
                    
            return View(vehiculo);
        }

        // GET: Vehiculos/Create
        public IActionResult Create()
        {
            ViewData["listTipo"] = _context.TipoVehiculo.ToList();
            ViewData["listProp"] = _context.Empleados.ToList();
             
            return View();
        }

        // POST: Vehiculos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Placa,TipoId,PropietarioId,Cilindraje,Tiempos,Modelo,NumPuertas,Photo")] Vehiculo vehiculo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(vehiculo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
           
            return View(vehiculo);
        }

        // GET: Vehiculos/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null || _context.Vehiculos == null)
            {
                return NotFound();
            }

            var vehiculo = await _context.Vehiculos.FindAsync(id);
            if (vehiculo == null)
            {
                return NotFound();
            }
            ViewData["listTipo"] = _context.TipoVehiculo.ToList();
            ViewData["listProp"] = _context.Empleados.ToList();
            return View(vehiculo);
        }

        // POST: Vehiculos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Placa,TipoId,PropietarioId,Cilindraje,Tiempos,Modelo,NumPuertas,Photo")] Vehiculo vehiculo)
        {
            if (id != vehiculo.Placa)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vehiculo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VehiculoExists(vehiculo.Placa))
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
            return View(vehiculo);
        }

        // GET: Vehiculos/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null || _context.Vehiculos == null)
            {
                return NotFound();
            }

            var vehiculo = await _context.Vehiculos
                .FirstOrDefaultAsync(m => m.Placa == id);
            if (vehiculo == null)
            {
                return NotFound();
            }

            return View(vehiculo);
        }

        // POST: Vehiculos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            if (_context.Vehiculos == null)
            {
                return Problem("Entity set 'Conexion.Vehiculos'  is null.");
            }
            var vehiculo = await _context.Vehiculos.FindAsync(id);
            if (vehiculo != null)
            {
                _context.Vehiculos.Remove(vehiculo);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VehiculoExists(string id)
        {
          return (_context.Vehiculos?.Any(e => e.Placa == id)).GetValueOrDefault();
        }
    }
}
