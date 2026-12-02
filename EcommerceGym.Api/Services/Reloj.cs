namespace EcommerceGym.Api.Services;

public static class Reloj
{
    private static readonly TimeZoneInfo Zona = Buscar();

    // Hora de Argentina, sin importar la zona horaria del servidor
    public static DateTime Ahora => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Zona);

    private static TimeZoneInfo Buscar()
    {
        // Windows usa "Argentina Standard Time"; Linux, el identificador IANA
        foreach (var id in new[] { "Argentina Standard Time", "America/Argentina/Buenos_Aires" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException) { }
        }

        return TimeZoneInfo.CreateCustomTimeZone("ART", TimeSpan.FromHours(-3), "Argentina", "Argentina");
    }
}