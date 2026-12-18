using Microsoft.AspNetCore.Mvc;
using VidaSana.Models;

namespace VidaSana.Controllers;

public class CitasController : Controller
{
    // Lista en memoria: los datos se pierden al detener la aplicación.
    private static readonly List<Cita> citas =
    [
        new() { Id = 1, Paciente = "Carla Méndez Rojas", Cedula = "6543210", FechaNacimiento = new(1988, 4, 12), Especialidad = "Medicina general", FechaCita = DiaHabil(0), Hora = "08:30", Motivo = "Control de presión" },
        new() { Id = 2, Paciente = "Mateo Suárez Lima", Cedula = "9876543", FechaNacimiento = DateTime.Today.AddYears(-7), Especialidad = "Pediatría", FechaCita = DiaHabil(0), Hora = "10:00" },
        new() { Id = 3, Paciente = "Jorge Peña Vaca", Cedula = "3456789", FechaNacimiento = new(1975, 9, 30), Especialidad = "Odontología", FechaCita = DiaHabil(1), Hora = "09:00", Motivo = "Dolor de muela" },
        new() { Id = 4, Paciente = "Lucía Arteaga Cruz", Cedula = "8123456", FechaNacimiento = new(1996, 1, 21), Especialidad = "Medicina general", FechaCita = DiaHabil(4), Hora = "15:30" },
    ];

    // Citas de ejemplo: si el día cae domingo, se pasa al lunes.
    private static DateTime DiaHabil(int dias)
    {
        var fecha = DateTime.Today.AddDays(dias);
        return fecha.DayOfWeek == DayOfWeek.Sunday ? fecha.AddDays(1) : fecha;
    }

    // GET /Citas  o  /Citas?especialidad=Pediatría
    public IActionResult Index(string? especialidad)
    {
        var resultado = citas
            .Where(c => string.IsNullOrEmpty(especialidad) || c.Especialidad == especialidad)
            .OrderBy(c => c.FechaCita)
            .ThenBy(c => c.Hora)
            .ToList();

        ViewBag.Especialidad = especialidad;
        ViewBag.Total = citas.Count;
        return View(resultado);
    }

    // GET /Citas/Crear
    public IActionResult Crear()
    {
        return View(new Cita());
    }

    // POST /Citas/Crear
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(Cita cita)
    {
        // Las reglas con [Required], [StringLength], etc. ya se revisaron solas.
        // Aquí se agregan las que dependen de la fecha actual o de otro campo.
        foreach (var (campo, mensaje) in cita.ValidarReglas())
        {
            ModelState.AddModelError(campo, mensaje);
        }

        if (!ModelState.IsValid)
        {
            // Se devuelve la misma cita: así no se borra lo que ya se escribió.
            return View(cita);
        }

        cita.Id = citas.Max(c => c.Id) + 1;
        citas.Add(cita);

        TempData["Mensaje"] = $"Cita guardada: {cita.Paciente}, {cita.FechaCita:dd/MM/yyyy} a las {cita.Hora}.";
        TempData["NuevaId"] = cita.Id;
        return RedirectToAction(nameof(Index));
    }
}
