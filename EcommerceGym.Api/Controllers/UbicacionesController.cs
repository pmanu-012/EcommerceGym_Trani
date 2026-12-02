using System.Security.Claims;
using EcommerceGym.Api.Data;
using EcommerceGym.Api.Services;
using EcommerceGym.Shared.DTOs;
using EcommerceGym.Shared.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceGym.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UbicacionesController : ControllerBase
{
    private readonly AppDbContext _db;
    public UbicacionesController(AppDbContext db) => _db = db;

    [HttpGet("provincias")]
    public async Task<ActionResult<List<OpcionDto>>> Provincias() =>
        await _db.Provincias.AsNoTracking()
            .OrderBy(p => p.Nombre)
            .Select(p => new OpcionDto { Id = p.IdProvincia, Nombre = p.Nombre })
            .ToListAsync();

    // GET api/ubicaciones/localidades?idProvincia=5&buscar=santa
    [HttpGet("localidades")]
    public async Task<ActionResult<List<LocalidadDto>>> Localidades(int idProvincia, string? buscar)
    {
        var texto = buscar?.Trim() ?? string.Empty;
        if (texto.Length < 2) return new List<LocalidadDto>();

        return await _db.Localidades.AsNoTracking()
            .Where(l => l.IdProvincia == idProvincia && l.Nombre.Contains(texto))
            .OrderBy(l => l.Nombre.StartsWith(texto) ? 0 : 1)   // primero las que empiezan con el texto
            .ThenBy(l => l.Nombre)
            .Take(20)
            .Select(l => new LocalidadDto
            {
                IdLocalidad = l.IdLocalidad,
                Nombre = l.Nombre,
                Departamento = l.Departamento
            })
            .ToListAsync();
    }

    // Carga o actualiza provincias y localidades desde Georef (se puede repetir sin duplicar)
    [HttpPost("importar")]
    [Authorize(Roles = "Administrador")]
    public async Task<ActionResult<ResumenImportacion>> Importar(
        [FromServices] GeorefService georef, [FromServices] AuditoriaService auditoria)
    {
        try
        {
            var resumen = await georef.ImportarAsync();

            var idUsuario = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            auditoria.Registrar(idUsuario, AccionAuditoria.Modificar, "Ubicaciones", 0, null, resumen);
            await _db.SaveChangesAsync();

            return resumen;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException)
        {
            return StatusCode(StatusCodes.Status502BadGateway,
                new { mensaje = "No se pudo obtener la información de Georef. Intentá de nuevo más tarde." });
        }
    }
}