using Microsoft.AspNetCore.Mvc;
using TareaS04Grupo6DBP.Models;
namespace TareaS04Grupo6DBP.Controllers;
    
    public class Caso3Controller : Controller
    {
        public IActionResult Caso3(Caso3 persona)
        {
            double imc = persona.Peso / (persona.Estatura * persona.Estatura);

            if (imc < 20 && imc > 0)
            {
                persona.GradoObesidad = "Delgado";
            }
            else if (imc >= 20 && imc < 25)
            {
                persona.GradoObesidad = "Normal";
            }
            else if (imc >= 25 && imc < 27)
            {
                persona.GradoObesidad = "Sobrepeso";
            }
            else if (imc >= 27)
            {
                persona.GradoObesidad = "Obesidad";
            }
            else
            {
                persona.GradoObesidad = "Datos no validos";
            }
            return View(persona);
        }

    }

    