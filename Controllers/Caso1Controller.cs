using Microsoft.AspNetCore.Mvc;
using TareaS04Grupo6DBP.Models;

namespace TareaS04Grupo6DBP.Controllers;

public class Caso1Controller : Controller
{
    private static List<Caso1> listaCaso1 = new List<Caso1>();


    public IActionResult Caso1()
    {

        return View(listaCaso1);
    }


    [HttpPost]
    public IActionResult HallarCategoria(Caso1 estudiante)
    {
        if (estudiante.Promedio >= 17)
        {
            estudiante.Categoria = "A";
            listaCaso1.Add(estudiante);
        }
        else if (estudiante.Promedio >= 14 && estudiante.Promedio < 17)
        {
            estudiante.Categoria = "B";
            listaCaso1.Add(estudiante);
        }
        else if (estudiante.Promedio >= 11 && estudiante.Promedio < 14)
        {
            estudiante.Categoria = "C";
            listaCaso1.Add(estudiante);
        }
        else if (estudiante.Promedio < 11 && estudiante.Promedio >= 0)
        {
            estudiante.Categoria = "D";
            listaCaso1.Add(estudiante);
        }
        else
        {
            estudiante.Categoria = "Categoria no valida";
            listaCaso1.Add(estudiante);
        }

        return RedirectToAction("Caso1");
    }
}
