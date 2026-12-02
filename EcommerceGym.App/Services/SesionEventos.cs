namespace EcommerceGym.App.Services;

// Avisa que la API rechazó el token (sesión vencida o cuenta dada de baja)
public class SesionEventos
{
    //event indica que se trata de una notificación que puede ser escuchada por otros componentes de la aplicación
    //action es un método sin parámetros y sin valor de retorno.
    public event Action? Expirada;
    //ejecuta el evento Expirada, notificando a los suscriptores que la sesión ha expirado
    public void NotificarExpirada() => Expirada?.Invoke();
}