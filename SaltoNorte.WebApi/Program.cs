using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using SaltoNorte.Application;
using SaltoNorte.Domain;
using SaltoNorte.Domain.Repositories;
using SaltoNorte.Infrastructure.BaseDeDatos;
using SaltoNorte.Infrastructure.Repositorios;
using SaltoNorte.WebApi;
using System.Net;
using System.Net.Mail;
using SaltoNorte.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var cadenaConexion = builder.Configuration.GetConnectionString("SaltoNorte")
    ?? throw new InvalidOperationException(
        "Falta la cadena de conexión 'SaltoNorte'.");

builder.Services.AddDbContext<AppDbContext>(opciones =>
    opciones.UseSqlServer(cadenaConexion));

builder.Services.AddScoped<IRepositorioReservas, RepositorioReservas>();
builder.Services.AddScoped<IRepositorioCuentasUsuario, RepositorioCuentasUsuario>();
builder.Services.AddScoped<IRepositorioEspacios, RepositorioEspacios>();
builder.Services.AddScoped<IRepositorioDisponibilidad, RepositorioDisponibilidad>();
builder.Services.AddScoped<ConsultarDisponibilidad>();
builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);
builder.Services.AddScoped<IAltaReserva, AltaReservaSql>();
builder.Services.AddScoped<CrearReserva>();

builder.Services.AddScoped<ReglaPrecio>(_ =>
    new ReglaAltaDemanda(
        builder.Configuration.GetValue<decimal>("Precios:RecargoAltaDemanda")));

builder.Services.AddScoped<ReglaPrecio>(_ =>
    new ReglaCategoriaSocio(
        CategoriaSocio.Premium,
        builder.Configuration.GetValue<decimal>("Precios:DescuentoPremium")));

builder.Services.AddScoped<ReglaPrecio>(servicios =>
{
    var configuracion = servicios.GetRequiredService<IConfiguration>();

    var promociones = configuracion
        .GetSection("Precios:Promociones")
        .Get<PromocionConfigurada[]>() ?? [];

    return new MejorPromocion(
        promociones.Select(promocion => promocion.CrearRegla()));
});
builder.Services.AddScoped<CalculadorPrecio>();
builder.Services.AddScoped<ServicioDeReservas>();

builder.Services.AddScoped<IRepositorioSocios, RepositorioSocios>();
builder.Services.AddScoped<ActualizarMorosidadSocio>();

builder.Services.AddScoped<IPasswordHasher<CuentaUsuario>, PasswordHasher<CuentaUsuario>>();
builder.Services.AddScoped<ValidarCredenciales>();
builder.Services.AddScoped<ConsultarEspacios>();
builder.Services.AddScoped<CrearEspacio>();
builder.Services.AddScoped<ActualizarEstadoEspacio>();

builder.Services.AddScoped<ConsultarReservasDeSocio>();

builder.Services.AddScoped<SmtpClient>(servicios =>
{
    var entorno = servicios.GetRequiredService<IHostEnvironment>();
    var configuracion = servicios.GetRequiredService<IConfiguration>();

    if (entorno.IsDevelopment())
    {
        string carpeta = Path.Combine(
            Path.GetTempPath(),
            "SaltoNorte",
            "Correos");

        Directory.CreateDirectory(carpeta);

        return new SmtpClient
        {
            DeliveryMethod = SmtpDeliveryMethod.SpecifiedPickupDirectory,
            PickupDirectoryLocation = carpeta
        };
    }

    string servidor = configuracion["Correo:Servidor"]
        ?? throw new InvalidOperationException("Falta configurar Correo:Servidor.");

    var cliente = new SmtpClient(
        servidor,
        configuracion.GetValue<int?>("Correo:Puerto") ?? 587)
    {
        DeliveryMethod = SmtpDeliveryMethod.Network,
        EnableSsl = true,
        Timeout = 10000
    };

    string? usuario = configuracion["Correo:Usuario"];

    if (!string.IsNullOrWhiteSpace(usuario))
    {
        cliente.Credentials = new NetworkCredential(
            usuario,
            configuracion["Correo:Password"]);
    }

    return cliente;
});

builder.Services.AddScoped<ObservadorReserva>(servicios =>
{
    var configuracion = servicios.GetRequiredService<IConfiguration>();

    return new AvisadorReservaPorCorreo(
        servicios.GetRequiredService<IRepositorioSocios>(),
        () => servicios.GetRequiredService<SmtpClient>(),
        configuracion["Correo:Remitente"] ?? "reservas@saltonorte.example");
});

builder.Services.AddScoped<PublicadorEventosReserva>(servicios =>
{
    var publicador = new PublicadorEventosReserva();

    foreach (var observador in servicios.GetServices<ObservadorReserva>())
    {
        publicador.Suscribir(observador);
    }

    return publicador;
});

builder.Services.AddScoped<ConfirmarPagoReserva>();
builder.Services.AddScoped<CancelarReservaPropia>();

var claveConfigurada = builder.Configuration["Jwt:Clave"]
    ?? throw new InvalidOperationException("Falta configurar Jwt:Clave.");

var claveJwt = new SymmetricSecurityKey(
    Convert.FromBase64String(claveConfigurada));

builder.Services.AddSingleton(new EmisorJwt(claveJwt));

builder.Services
    .AddAuthentication("SaltoNorteJwt")
    .AddJwtBearer("SaltoNorteJwt", opciones =>
    {
        opciones.MapInboundClaims = false;

        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = claveJwt,
            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },

            ValidateIssuer = true,
            ValidIssuer = EmisorJwt.Emisor,

            ValidateAudience = true,
            ValidAudience = EmisorJwt.Audiencia,

            ValidateLifetime = true,
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();

builder.Services.AddOpenApi(opciones =>
{
    const string esquema = "SaltoNorteJwt";

    opciones.AddDocumentTransformer((documento, contexto, cancelacion) =>
    {
        documento.Components ??= new OpenApiComponents();
        documento.Components.SecuritySchemes ??=
            new Dictionary<string, IOpenApiSecurityScheme>();

        documento.Components.SecuritySchemes[esquema] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Pegá el valor de accessToken obtenido en el login."
        };

        return Task.CompletedTask;
    });

    opciones.AddOperationTransformer((operacion, contexto, cancelacion) =>
    {
        var metadatos = contexto.Description.ActionDescriptor.EndpointMetadata;

        if (metadatos.OfType<IAuthorizeData>().Any() &&
            !metadatos.OfType<IAllowAnonymous>().Any())
        {
            operacion.Security ??= [];
            operacion.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(esquema, contexto.Document)] = []
            });
        }

        return Task.CompletedTask;
    });
});

builder.Services.AddHealthChecks();

var app = builder.Build();

if (args.Contains("--cargar-cuentas-demo"))
{
    await CargaCuentasDemo.EjecutarAsync(app.Services);
    return;
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(opciones =>
    {
        opciones.SwaggerEndpoint("/openapi/v1.json", "SaltoNorte API");
    });
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();