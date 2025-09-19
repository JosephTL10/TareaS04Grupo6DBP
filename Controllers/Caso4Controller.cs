using Microsoft.AspNetCore.Mvc;
using TareaS04Grupo6DBP.Models;
namespace TareaS04Grupo6DBP.Controllers;

public class Caso4Controller : Controller
{

    [HttpGet]
    public IActionResult Caso4()
    {

        Random rd = new Random();
        var model = new Caso4();
        model.PrecioNormal = rd.Next(100, 500);

        return View(model);
    }
    
    [HttpPost]
    public IActionResult HallarChocolates(Caso4 cliente)
    {
        // Precio unitario con aumento del 35%
        double precioUnitarioSemanaSanta = cliente.PrecioNormal * 1.35;

        // Importe total (precio unitario con aumento * cantidad)
        cliente.PrecioSemanaSanta = precioUnitarioSemanaSanta * cliente.Cantidad;

        // Chocolates de obsequio
        cliente.Chocolates = cliente.Cantidad * 3;

        return View("Caso4", cliente);
    }

}