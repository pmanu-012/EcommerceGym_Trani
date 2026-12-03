using System.Net.Http.Json;
using EcommerceGym.Shared.DTOs;
using EcommerceGym.Shared.Enums;

namespace EcommerceGym.App.Services;

public class ProductoService
{
    private readonly HttpClient _http;
    public ProductoService(HttpClient http) => _http = http;

    public async Task<List<ProductoDto>> GetProductosAsync(
        int? idCategoria = null, int? idSubcategoria = null, string? buscar = null,
        bool soloOfertas = false, string? orden = null,
        UsoProducto? uso = null, MaterialProducto? material = null, int? idDisciplina = null)
    {
        var qs = new List<string>();
        if (idCategoria.HasValue) qs.Add($"idCategoria={idCategoria}");
        if (idSubcategoria.HasValue) qs.Add($"idSubcategoria={idSubcategoria}");
        if (!string.IsNullOrWhiteSpace(buscar)) qs.Add($"buscar={Uri.EscapeDataString(buscar)}");
        if (soloOfertas) qs.Add("soloOfertas=true");
        if (!string.IsNullOrWhiteSpace(orden)) qs.Add($"orden={orden}");
        if (uso.HasValue) qs.Add($"uso={uso}");
        if (material.HasValue) qs.Add($"material={material}");
        if (idDisciplina.HasValue) qs.Add($"idDisciplina={idDisciplina}");

    var url = "api/productos" + (qs.Count > 0 ? "?" + string.Join("&", qs) : "");
        return await _http.GetFromJsonAsync<List<ProductoDto>>(url) ?? new();
    }

    public async Task<ProductoDetalleDto?> GetDetalleAsync(int id)
    {
        var resp = await _http.GetAsync($"api/productos/{id}");
        if (resp.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<ProductoDetalleDto>();
    }
}