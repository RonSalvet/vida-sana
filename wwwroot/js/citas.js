// Validaciones en el navegador que no trae la librería jquery-validate.
// El servidor las repite en Cita.ValidarReglas(), por si el navegador no las hace.

// Regla "domingo": getDay() devuelve 0 cuando la fecha cae domingo.
$.validator.addMethod("domingo", function (valor) {
    return valor === "" || new Date(valor + "T00:00").getDay() !== 0;
});
$.validator.unobtrusive.adapters.addBool("domingo");

// Regla "pediatria": el paciente debe tener menos de 15 años el día de la cita.
$.validator.addMethod("pediatria", function (valor) {
    const nacimiento = $("#FechaNacimiento").val();
    if (valor !== "Pediatría" || nacimiento === "") return true;

    const cumple15 = new Date(nacimiento + "T00:00");
    cumple15.setFullYear(cumple15.getFullYear() + 15);

    const fechaCita = $("#FechaCita").val();
    const diaDeAtencion = fechaCita === "" ? new Date() : new Date(fechaCita + "T00:00");
    return cumple15 > diaDeAtencion;
});
$.validator.unobtrusive.adapters.addBool("pediatria");

$(function () {
    // Si cambia una fecha, se vuelve a revisar la especialidad ya elegida.
    $("#FechaNacimiento, #FechaCita").on("change", function () {
        if ($("#Especialidad").val() !== "") $("#Especialidad").valid();
    });

    // Las listas y las fechas se revisan apenas se elige un valor.
    $("select, input[type=date]").on("change", function () {
        $(this).valid();
    });

    // Contador visible del motivo.
    function actualizarContador() {
        $("#contador").text($("#Motivo").val().length + " de 200 caracteres");
    }
    $("#Motivo").on("input", actualizarContador);
    actualizarContador();

    // Si el servidor devolvió errores, el cursor va al primer campo que falló.
    $(".input-validation-error").first().trigger("focus");
});
