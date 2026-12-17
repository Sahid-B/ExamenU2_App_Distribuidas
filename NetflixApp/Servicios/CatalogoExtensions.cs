using NetflixApp.Eventos;

namespace NetflixApp.Servicios;

public static class CatalogoExtensions
{
    // Unico lugar donde se eligen las clases concretas
    public static IServiceCollection AddCatalogo(this IServiceCollection servicios)
    {
        servicios.AddHttpContextAccessor();
        servicios.AddScoped<IUsuarioActual, UsuarioActual>();
        servicios.AddScoped(typeof(IContenidoServicio<>), typeof(ContenidoServicio<>));
        servicios.AddScoped<INotificadorContenido, NotificadorContenido>();

        // Para agregar otra reaccion basta registrar un observador mas aqui (OCP)
        servicios.AddSingleton<IObservadorContenido, ObservadorRegistro>();
        servicios.AddSingleton<ObservadorActividad>();
        servicios.AddSingleton<IObservadorContenido>(s => s.GetRequiredService<ObservadorActividad>());

        return servicios;
    }
}
