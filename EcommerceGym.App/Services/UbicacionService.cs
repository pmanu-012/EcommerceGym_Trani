using System.Net.Http.Json;
using EcommerceGym.Shared.DTOs;

namespace EcommerceGym.App.Services;

public class UbicacionService
{
    private readonly HttpClient _http;
    private List<OpcionDto>? _provincias;

    public UbicacionService(HttpClient http) => _http = http;

    // Las provincias no cambian: se piden una sola vez
    public async Task<List<OpcionDto>> ProvinciasAsync()
    {
        if (_provincias is { Count: > 0 }) return _provincias;
        _provincias = await _http.GetFromJsonAsync<List<OpcionDto>>("api/ubicaciones/provincias") ?? new();
        return _provincias;
    }

    public async Task<List<LocalidadDto>> BuscarLocalidadesAsync(int idProvincia, string texto) =>
        await _http.GetFromJsonAsync<List<LocalidadDto>>(
            $"api/ubicaciones/localidades?idProvincia={idProvincia}&buscar={Uri.EscapeDataString(texto)}") ?? new();
}