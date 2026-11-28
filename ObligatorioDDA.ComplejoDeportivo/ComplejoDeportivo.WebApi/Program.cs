using System.Text;
using System.Text.Json.Serialization;
using ComplejoDeportivo.Application.Abstracciones;
using ComplejoDeportivo.Application.Notificaciones;
using ComplejoDeportivo.Application.Services;
using ComplejoDeportivo.Domain.Excepciones;
using ComplejoDeportivo.Domain.Repositories;
using ComplejoDeportivo.Domain.Strategies;
using ComplejoDeportivo.DomainServices;
using ComplejoDeportivo.Infrastructure;
using ComplejoDeportivo.Infrastructure.BaseDeDatos;
using ComplejoDeportivo.Infrastructure.Notificaciones;
using ComplejoDeportivo.Infrastructure.Servicios;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Controladores y serialización legible de Enums
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();

// 2. Swagger con soporte para botón "Authorize" (JWT Bearer)
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Complejo Deportivo Salto Norte API",
        Version = "v1"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Pegá tu token JWT (sin escribir la palabra Bearer)."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// 3. Base de datos SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("sqlserver")));

// 4. Registro de Arquitectura Onion (Puertos, Adaptadores, Estrategias y Servicios)
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddSingleton<IRelojSistema, RelojSistema>();
builder.Services.AddSingleton<IEncriptadorPassword, EncriptadorPassword>();
builder.Services.AddScoped<IGeneradorTokenJwt, GeneradorTokenJwt>();

// Estrategias de precios activas
builder.Services.AddScoped<CalculadoraPrecioReserva>(_ => new CalculadoraPrecioReserva(
    new IReglaPrecio[]
    {
        new ReglaAltaDemanda(),
        new ReglaDescuentoCategoria(),
        new PromoMartesAJuevesTarde(),
        new PromoMasDeUnaFranja()
    }));

// Patrón Observer (suscripción de canales de aviso)
builder.Services.AddScoped<IObservadorReserva, NotificadorLog>();
builder.Services.AddScoped<IObservadorReserva, NotificadorEmailSimulado>();
builder.Services.AddScoped<IObservadorReserva, NotificadorWhatsAppSimulado>();
builder.Services.AddScoped<PublicadorEventosReserva>(sp =>
{
    var observadores = sp.GetServices<IObservadorReserva>();
    return new PublicadorEventosReserva(observadores);
});

// Servicios de Aplicación (Casos de uso)
builder.Services.AddScoped<EspacioService>();
builder.Services.AddScoped<SocioService>();
builder.Services.AddScoped<ReservaService>();
builder.Services.AddScoped<AuthService>();

// 5. Autenticación JWT
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Falta configurar 'Jwt:Key'.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "ComplejoDeportivoApi",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "ComplejoDeportivoClientes",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddProblemDetails();

var app = builder.Build();

// 6. Manejo global de excepciones (ProblemDetails RFC 7807)
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        var (status, title, detail) = exception switch
        {
            ExcepcionEntidadNoEncontrada e => (StatusCodes.Status404NotFound, "Recurso no encontrado", e.Message),
            ExcepcionDeDominio e => (StatusCodes.Status422UnprocessableEntity, "Regla de negocio incumplida", e.Message),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "Conflicto de concurrencia",
                "El recurso fue modificado simultáneamente por otra operación. Reintentar."),
            _ => (StatusCodes.Status500InternalServerError, "Error inesperado", (string?)null)
        };

        context.Response.StatusCode = status;
        await Results.Problem(title: title, detail: detail, statusCode: status).ExecuteAsync(context);
    });
});

// Swagger solo en desarrollo (por seguridad en producción)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// Endpoint de salud para verificar arranque en Azure
app.MapGet("/health", () => Results.Ok(new { status = "Healthy", timestampUtc = DateTime.UtcNow }))
   .AllowAnonymous();

app.MapControllers();

// 7. Ejecutar migraciones pendientes y datos semilla al iniciar
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var encriptador = scope.ServiceProvider.GetRequiredService<IEncriptadorPassword>();
    await DbInitializer.SeedAsync(dbContext, encriptador);
}

app.Run();