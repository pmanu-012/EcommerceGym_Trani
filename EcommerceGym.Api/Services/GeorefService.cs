using System.Net.Http.Json;
using EcommerceGym.Api.Data;
using EcommerceGym.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceGym.Api.Services;

public record ResumenImportacion(int Provincias, int Localidades, int ProvinciasNuevas, int LocalidadesNuevas);

// Importa provincias y localidades desde la API Georef (datos oficiales de Argentina)
// Es idempotente: si lo ejecutás de nuevo, agrega lo que falta y actualiza nombres,
// sin duplicar ni borrar (borrar rompería los pedidos que ya las usan).
public class GeorefService
{
    private const int TamanoPagina = 1000;

    private readonly HttpClient _http;
    private readonly AppDbContext _db;

    public GeorefService(HttpClient http, AppDbContext db)
    {
        _http = http;
        _db = db;
    }

    public async Task<ResumenImportacion> ImportarAsync()
    {
        var respuesta = await _http.GetFromJsonAsync<RespuestaProvincias>("provincias?max=100");
        if (respuesta?.Provincias is not { Count: > 0 })
            throw new InvalidOperationException("Georef no devolvió provincias.");

        var provincias = await _db.Provincias.ToDictionaryAsync(p => p.CodigoGeoref);
        var localidades = await _db.Localidades.ToDictionaryAsync(l => l.CodigoGeoref);
        int provinciasNuevas = 0, localidadesNuevas = 0;

        foreach (var gp in respuesta.Provincias)
        {
            if (!provincias.TryGetValue(gp.Id, out var provincia))
            {
                provincia = new Provincia { CodigoGeoref = gp.Id };
                _db.Provincias.Add(provincia);
                provincias[gp.Id] = provincia;
                provinciasNuevas++;
            }
            provincia.Nombre = gp.Nombre;

            foreach (var gl in await LocalidadesAsync(gp.Id))
            {
                if (!localidades.TryGetValue(gl.Id, out var localidad))
                {
                    localidad = new Localidad { CodigoGeoref = gl.Id, Provincia = provincia };
                    _db.Localidades.Add(localidad);
                    localidades[gl.Id] = localidad;
                    localidadesNuevas++;
                }
                localidad.Nombre = gl.Nombre;
                localidad.Departamento = gl.Departamento?.Nombre;
            }

            await _db.SaveChangesAsync();   // se guarda provincia por provincia
        }

        return new ResumenImportacion(provincias.Count, localidades.Count, provinciasNuevas, localidadesNuevas);
    }

    private async Task<List<GeorefLocalidad>> LocalidadesAsync(string idProvincia)
    {
        var todas = new List<GeorefLocalidad>();
        while (true)
        {
            var pagina = await _http.GetFromJsonAsync<RespuestaLocalidades>(
                $"localidades?provincia={idProvincia}&max={TamanoPagina}&inicio={todas.Count}");

            var items = pagina?.Localidades ?? new();
            todas.AddRange(items);

            if (items.Count < TamanoPagina || todas.Count >= (pagina?.Total ?? 0))
                return todas;
        }
    }

    // Solo los campos de la respuesta de Georef que se usan
    private record RespuestaProvincias(List<GeorefProvincia> Provincias);
    private record GeorefProvincia(string Id, string Nombre);
    private record RespuestaLocalidades(List<GeorefLocalidad> Localidades, int Total);
    private record GeorefLocalidad(string Id, string Nombre, GeorefNombre? Departamento);
    private record GeorefNombre(string? Nombre);
}