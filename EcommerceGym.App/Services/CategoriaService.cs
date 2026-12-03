using System.Net.Http.Json;
using EcommerceGym.Shared.DTOs;

namespace EcommerceGym.App.Services;

public class CategoriaService
{
    private readonly HttpClient _http;
    private List<CategoriaDto>? _cache;
    private List<OpcionDto>? _disciplinas;

    public CategoriaService(HttpClient http) => _http = http;

    public async Task<List<CategoriaDto>> GetCategoriasAsync() =>
        _cache ??= await _http.GetFromJsonAsync<List<CategoriaDto>>("api/categorias") ?? new();
    //metodo que funciona de la siguiente manera: si _disciplinas es null, se hace la llamada HTTP para obtener las disciplinas y se asigna a _disciplinas. Si _disciplinas ya tiene un valor, simplemente se devuelve ese valor sin hacer la llamada HTTP nuevamente.
    //idem para GetCategoriasAsync

    public async Task<List<OpcionDto>> GetDisciplinasAsync() =>
        _disciplinas ??= await _http.GetFromJsonAsync<List<OpcionDto>>("api/catalogos/disciplinas") ?? new();
}