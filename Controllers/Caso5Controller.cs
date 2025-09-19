using Microsoft.AspNetCore.Mvc;
using TareaS04Grupo6DBP.Models;
namespace TareaS04Grupo6DBP.Controllers;

public class Caso5Controller : Controller
{


    public IActionResult Caso5(Caso5 compra)
    {

        compra.ImporteCompra = compra.Precio * compra.Cantidad;

        compra.ImporteDescuento = compra.ImporteCompra * 0.12;
        compra.ImporteTransporte = compra.Distancia * compra.CuotaKilometro;
        
        compra.ImporteTotal = compra.ImporteCompra - compra.ImporteDescuento + compra.ImporteTransporte;

        return View(compra);
    }

}
