var builder = WebApplication.CreateBuilder(args);

// Los adaptadores de entrada (Controllers) y de salida (Persistence,
// Infrastructure) se registraran aqui conforme avancen las siguientes
// etapas, respetando la regla de dependencia de la Arquitectura Hexagonal:
// Api, Persistence e Infrastructure dependen de Core, y Core depende
// unicamente de Domain. Domain no depende de ningun otro proyecto.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

app.MapGet("/health", () => Results.Ok(new { status = "ok", proyecto = "MedicalAppointments.Api" }));

app.Run();
