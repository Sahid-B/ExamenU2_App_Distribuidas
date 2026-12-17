namespace NetflixApp.Eventos;

public enum TipoEvento { Creado, Editado, Eliminado }

// Lo que ocurrio en el catalogo
public record EventoContenido(
    TipoEvento Tipo, string Entidad, long Id, string Titulo, string Usuario, DateTime Fecha);
