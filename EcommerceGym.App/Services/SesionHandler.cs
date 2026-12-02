using System.Net;

namespace EcommerceGym.App.Services;

//Revisa cada respuesta de la API, y si llega un 401 a una petición que llevaba token, avisa que la sesión no es válida
public class SesionHandler : DelegatingHandler
{
    private readonly SesionEventos _eventos;

    public SesionHandler(SesionEventos eventos) : base(new HttpClientHandler()) => _eventos = eventos;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var resp = await base.SendAsync(request, cancellationToken);

        // Un 401 con token enviado (fuera del login y el registro) significa que la sesión ya no es válida
        if (resp.StatusCode == HttpStatusCode.Unauthorized
            && request.Headers.Authorization is not null
            && request.RequestUri?.AbsolutePath.Contains("/api/auth/") != true)
        {
            _eventos.NotificarExpirada();
        }

        return resp;
    }
}