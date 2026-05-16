using Microsoft.AspNetCore.Mvc;
using DetalleMVC.Models;

namespace DetalleMVC.Controllers;

public class ProductoController : Controller
{
    [HttpGet]
    public IActionResult Lista()
    {
        var productos = new List<Producto>();

        for (int i = 1; i <= 10; i++)
        {
            var producto = new Producto
            {
                Id = i,
                Nombre = "Producto" + i,
                Precio = i * 100.0
            };
            productos.Add(producto);
            
        }
        return View(productos);
        
    }
}
