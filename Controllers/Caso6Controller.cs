using Microsoft.AspNetCore.Mvc;
using TareaS04Grupo6DBP.Models;
namespace TareaS04Grupo6DBP.Controllers;

public class Caso6Controller : Controller
{
    public IActionResult Caso6(Caso6 venta)
    {
        venta.ImporteCompra = venta.Precio * venta.Cantidad;

        venta.Descuento1 = venta.ImporteCompra * 0.10;

        venta.Descuento2 = (venta.ImporteCompra - venta.Descuento1) * 0.10;

        venta.ImporteDescuento = venta.Descuento1 + venta.Descuento2;

        venta.ImportePagar = venta.ImporteCompra - venta.ImporteDescuento;

        return View(venta);
    }
}


