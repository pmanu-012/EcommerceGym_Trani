// using Android.Service.Carrier;
using EcommerceGym.App.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;

namespace EcommerceGym.App
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddAuthorizationCore();
            builder.Services.AddSingleton<TokenStore>();
            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddSingleton<AuthenticationStateProvider>(sp => sp.GetRequiredService<AuthService>());
            builder.Services.AddSingleton<SesionEventos>();
            builder.Services.AddSingleton(sp => new HttpClient(new SesionHandler(sp.GetRequiredService<SesionEventos>()))
            {
                BaseAddress = new Uri(ApiConfig.BaseUrl),
                Timeout = TimeSpan.FromSeconds(45)   // margen para el arranque lento de Somee
            });
            builder.Services.AddScoped<ProductoService>();
            builder.Services.AddSingleton<CategoriaService>();
            builder.Services.AddSingleton<CarritoService>();
            builder.Services.AddScoped<PedidoService>();
            builder.Services.AddScoped<AdminService>();
            builder.Services.AddScoped<ResenaService>();
            builder.Services.AddSingleton<UbicacionService>();
            return builder.Build();
        }
    }
}
