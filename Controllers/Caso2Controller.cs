using Microsoft.AspNetCore.Mvc;
using TareaS04Grupo6DBP.Models;
namespace TareaS04Grupo6DBP.Controllers;

    public class Caso2Controller : Controller
    {

        private static List<Caso2> listaProductos = new List<Caso2>();

        public IActionResult Caso2()
        {
            return View(listaProductos);
        }

        [HttpPost]
        public IActionResult CalcularDescuento(Caso2 compra)
        {
            if (compra.Cantidad <= 0)
            {
                compra.Descuento = 0.0;
                listaProductos.Add(compra);
            }
            else if (compra.Cantidad < 15)
            {
                compra.Descuento = 0.04;
                listaProductos.Add(compra);
            }
            else if (compra.Cantidad >= 15 && compra.Cantidad < 30)
            {
                compra.Descuento = 0.065;
                listaProductos.Add(compra);
            }
            else if (compra.Cantidad >= 30 && compra.Cantidad < 45)
            {
                compra.Descuento = 0.09;
                listaProductos.Add(compra);
            }
            else if (compra.Cantidad >= 45)
            {
                compra.Descuento = 0.115;
                listaProductos.Add(compra);
            }
            else
            {
                compra.Descuento = 0.0;
                listaProductos.Add(compra);
            }
            return RedirectToAction("Caso2");
        }

    }
