namespace NetflixApp.Observabilidad;

public static class ObservabilidadExtensions
{
    // Los logs siguen en la terminal y ademas se envian a Elasticsearch.
    // Si Elastic:Url no esta configurado, la aplicacion funciona igual sin enviarlos.
    public static WebApplicationBuilder AddObservabilidad(this WebApplicationBuilder builder)
    {
        var url = builder.Configuration["Elastic:Url"];
        if (string.IsNullOrWhiteSpace(url)) return builder;

        builder.Services.AddSingleton<ILoggerProvider>(_ =>
            new ElasticLoggerProvider(new EnvioElastic(new Uri(url))));

        // De la aplicacion se envia todo; del framework, solo advertencias y errores
        builder.Logging.AddFilter<ElasticLoggerProvider>(null, LogLevel.Warning);
        builder.Logging.AddFilter<ElasticLoggerProvider>("NetflixApp", LogLevel.Information);

        return builder;
    }
}
