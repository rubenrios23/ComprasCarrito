using Microsoft.AspNetCore.Mvc;
using ComprasCarrito.Models;
using System.Collections.Generic;
using System.Linq;

namespace ComprasCarrito.Controllers
{
    public class CarritoController : Controller
    {
        // Usamos una lista estática para que los datos no se pierdan al navegar
        private static List<Producto> productos = new List<Producto>();

        // 1. Vista: Tabla de productos (Captura 1)
        public IActionResult Index()
        {
            return View(productos);
        }

        // 2. Vista: Formulario para registrar (Captura 2) - GET
        public IActionResult Create()
        {
            return View();
        }

        // Procesa el registro del producto - POST
        [HttpPost]
        public IActionResult Create(Producto p)
        {
            // Generamos un ID basado en el último ID existente para evitar repetidos
            p.Id = productos.Count > 0 ? productos.Max(x => x.Id) + 1 : 1;
            productos.Add(p);
            return RedirectToAction("Index");
        }

        // 3. Vista: Botón/Página para borrar (Captura 3) - GET
        // Este método busca el producto y muestra la vista de confirmación
        public IActionResult Delete(int id)
        {
            var producto = productos.FirstOrDefault(p => p.Id == id);
            if (producto == null)
            {
                return NotFound();
            }
            return View(producto); // Retorna la vista Delete.cshtml con el objeto
        }

        // Acción que confirma el borrado - POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken] // Seguridad recomendada en ASP.NET
        public IActionResult DeleteConfirmed(int id)
        {
            var producto = productos.FirstOrDefault(p => p.Id == id);
            if (producto != null)
            {
                productos.Remove(producto);
            }
            return RedirectToAction("Index");
        }
    }
}