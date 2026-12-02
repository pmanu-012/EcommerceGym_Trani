using EcommerceGym.Api.Data;
using EcommerceGym.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Tokens.Experimental;
using System.Text;
using System.Security.Claims;
using Microsoft.AspNetCore.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<AuditoriaService>();
builder.Services.AddHttpClient<GeorefService>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["Georef:BaseUrl"] ?? "https://apis.datos.gob.ar/georef/api/v2.0/");
    c.Timeout = TimeSpan.FromSeconds(60);
});
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
     .AddJwtBearer(options =>
     {
         options.TokenValidationParameters = new TokenValidationParameters
         {
             ValidateIssuer = true,
             ValidateAudience = true,
             ValidateLifetime = true,
             ValidateIssuerSigningKey = true,
             ValidIssuer = builder.Configuration["Jwt:Issuer"],
             ValidAudience = builder.Configuration["Jwt:Audience"],
             IssuerSigningKey = new SymmetricSecurityKey(
     Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
             ClockSkew = TimeSpan.Zero
         };
         options.Events = new JwtBearerEvents
         {
             // Un token válido no alcanza: la cuenta tiene que seguir activa
             // Un usuario dado de baja pierde el acceso en su próxima acción, sin esperar 8 horas (tiempo de vida del token).
             OnTokenValidated = async ctx =>
                      {
                          var id = ctx.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                          var db = ctx.HttpContext.RequestServices.GetRequiredService<AppDbContext>();

                          if (!int.TryParse(id, out var idUsuario) ||
             !await db.Usuarios.AnyAsync(u => u.IdUsuario == idUsuario && u.Activo))
                              ctx.Fail("La cuenta no está activa.");
                      }
         };
     });

var app = builder.Build();
 using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Cualquier error no controlado: se registra en el log y se responde un mensaje en español
app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
 {
     var error = context.Features.Get<IExceptionHandlerFeature>()?.Error;
     var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
     logger.LogError(error, "Error no controlado en {Ruta}", context.Request.Path);

     context.Response.StatusCode = StatusCodes.Status500InternalServerError;
     await context.Response.WriteAsJsonAsync(new
     {
         mensaje = "Ocurrió un error inesperado en el servidor. Intentá de nuevo más tarde."
     });
 }));

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
