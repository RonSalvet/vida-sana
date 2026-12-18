using System.Globalization;

// Fechas y nombres de los días en español de Bolivia.
CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("es-BO");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("es-BO");

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(opciones =>
{
    // Mensaje en español cuando llega una fecha que no existe.
    opciones.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor(
        (valor, campo) => $"«{valor}» no es una fecha válida. Use día, mes y año.");
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

// La página de inicio es el listado de citas.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Citas}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
