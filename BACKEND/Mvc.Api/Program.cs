using DbModel.demoDb;
using Microsoft.EntityFrameworkCore;
// Usings de Persona y Tipo Documento
using Mvc.Bussnies.Persona;
using Mvc.Bussnies.PersonaTipoDocumentoB;
using Mvc.Repository.PersonaRepo.Contratos;
using Mvc.Repository.PersonaRepo.Implementacion;
using Mvc.Repository.PersonaTipoDocumentoRepo.Contratos;
using Mvc.Repository.PersonaTipoDocumentoRepo.Implementacion;
// NUEVOS USINGS: Signos, Perfiles y Compatibilidad
using Mvc.Bussnies.SignoZodiacalB;
using Mvc.Repository.SignoZodiacalRepo.Contratos;
using Mvc.Repository.SignoZodiacalRepo.Implementacion;
using Mvc.Bussnies.PerfilAstrologicoB;
using Mvc.Repository.PerfilAstrologicoRepo.Contratos;
using Mvc.Repository.PerfilAstrologicoRepo.Implementacion;
using Mvc.Bussnies.CompatibilidadParejaB;
using Mvc.Repository.CompatibilidadParejaRepo.Contratos;
using Mvc.Repository.CompatibilidadParejaRepo.Implementacion;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Configurar la conexión a la base de datos
builder.Services.AddDbContext<_demoContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("demoDb");
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});

// Inyección de dependencias - Repositories y Business
builder.Services.AddScoped<IPersonaRepository, PersonaRepository>();
builder.Services.AddScoped<IPersonaBussnies, PersonaBussnies>();

builder.Services.AddScoped<IPersonaTipoDocumentoRepository, PersonaTipoDocumentoRepository>();
builder.Services.AddScoped<IPersonaTipoDocumentoBussnies, PersonaTipoDocumentoBussnies>();

// NUEVAS INYECCIONES
builder.Services.AddScoped<ISignoZodiacalRepository, SignoZodiacalRepository>();
builder.Services.AddScoped<ISignoZodiacalBussnies, SignoZodiacalBussnies>();

builder.Services.AddScoped<IPerfilAstrologicoRepository, PerfilAstrologicoRepository>();
builder.Services.AddScoped<IPerfilAstrologicoBussnies, PerfilAstrologicoBussnies>();

builder.Services.AddScoped<ICompatibilidadParejaRepository, CompatibilidadParejaRepository>();
builder.Services.AddScoped<ICompatibilidadParejaBussnies, CompatibilidadParejaBussnies>();


// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();