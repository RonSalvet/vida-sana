using System.ComponentModel.DataAnnotations;

namespace VidaSana.Models;

// Representa una cita del consultorio y las reglas que debe cumplir.
public class Cita
{
    // Mensajes que se usan en el servidor (esta clase) y en el navegador (la vista).
    public const string MsgNacimientoFutura = "La fecha de nacimiento no puede ser futura. Elija hoy o una fecha anterior.";
    public const string MsgCitaPasada = "La fecha de la cita ya pasó. Elija hoy o una fecha posterior.";
    public const string MsgDomingo = "Los domingos no se atiende. Elija un día de lunes a sábado.";
    public const string MsgPediatria = "Pediatría atiende solo a menores de 15 años. Elija otra especialidad o revise la fecha de nacimiento.";

    public int Id { get; set; }

    [Required(ErrorMessage = "Escriba el nombre y apellido del paciente.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 60 caracteres.")]
    public string? Paciente
    {
        get;
        set => field = value?.Trim(); // Los espacios de los extremos no cuentan como letras.
    }

    [Required(ErrorMessage = "Escriba el número de cédula.")]
    [RegularExpression("^[0-9]{5,8}$", ErrorMessage = "Escriba solo números, entre 5 y 8 dígitos, sin puntos ni letras. Ej.: 7654321")]
    public string? Cedula { get; set; }

    [Required(ErrorMessage = "Elija la fecha de nacimiento del paciente.")]
    [DataType(DataType.Date)]
    public DateTime? FechaNacimiento { get; set; }

    [Required(ErrorMessage = "Elija una especialidad de la lista.")]
    public string? Especialidad { get; set; }

    [Required(ErrorMessage = "Elija la fecha de la cita.")]
    [DataType(DataType.Date)]
    public DateTime? FechaCita { get; set; }

    [Required(ErrorMessage = "Elija la hora de la cita.")]
    public string? Hora { get; set; }

    [StringLength(200, ErrorMessage = "El motivo admite hasta 200 caracteres. Acorte el texto.")]
    public string? Motivo
    {
        get;
        // El navegador envía cada salto de línea como 2 caracteres; se deja en 1, igual que el contador.
        set => field = value?.Replace("\r\n", "\n");
    }

    // Opciones de las listas desplegables.
    public static readonly List<string> Especialidades = ["Medicina general", "Pediatría", "Odontología"];
    public static readonly List<string> Horas = GenerarHoras();

    // 08:00, 08:30, 09:00 ... 18:00
    private static List<string> GenerarHoras()
    {
        var horas = new List<string>();
        for (int minutos = 8 * 60; minutos <= 18 * 60; minutos += 30)
        {
            horas.Add($"{minutos / 60:00}:{minutos % 60:00}");
        }
        return horas;
    }

    public bool EsDeHoy => FechaCita?.Date == DateTime.Today;

    // Reglas que dependen de la fecha actual, de una lista o de otro campo.
    // Devuelve el campo que falló y su mensaje, para mostrarlo junto a ese campo.
    public List<(string Campo, string Mensaje)> ValidarReglas()
    {
        var errores = new List<(string Campo, string Mensaje)>();
        var hoy = DateTime.Today;

        if (FechaNacimiento > hoy)
            errores.Add((nameof(FechaNacimiento), MsgNacimientoFutura));

        if (FechaCita < hoy)
            errores.Add((nameof(FechaCita), MsgCitaPasada));
        else if (FechaCita?.DayOfWeek == DayOfWeek.Sunday)
            errores.Add((nameof(FechaCita), MsgDomingo));

        if (Especialidad != null && !Especialidades.Contains(Especialidad))
            errores.Add((nameof(Especialidad), "Elija una especialidad de la lista."));

        if (Hora != null && !Horas.Contains(Hora))
            errores.Add((nameof(Hora), "Elija una hora de la lista, entre 08:00 y 18:00."));

        // La edad se calcula al día de la cita. Tiene menos de 15 años
        // si su cumpleaños número 15 es después de ese día.
        var diaDeAtencion = FechaCita ?? hoy;
        if (Especialidad == "Pediatría" && FechaNacimiento?.AddYears(15) <= diaDeAtencion)
            errores.Add((nameof(Especialidad), MsgPediatria));

        return errores;
    }
}
