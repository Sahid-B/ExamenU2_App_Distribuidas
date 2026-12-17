# NetflixApp

Plataforma web inspirada en un servicio de streaming. ASP.NET Core MVC (.NET 10), Entity Framework Core y PostgreSQL.

## Requisitos
- SDK de .NET 10
- PostgreSQL con `netflixdb-postgres.sql` restaurado en la base `netflix_db`

## Ejecución
1. Crear el rol `cruduser` con una contraseña propia.
2. Ejecutar `database/01_borrado_logico.sql` en `netflix_db` con el usuario `postgres`.
3. Configurar la conexión (no se guarda en el repositorio):

```
cd NetflixApp
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=netflix_db;Username=cruduser;Password=TU_CLAVE"
dotnet run
```

4. Copiar `NetflixApp/.env.example` como `NetflixApp/.env` y completar las claves antes de `dotnet run`.
5. Abrir http://localhost:5103

## Autenticación
- Interfaz web: inicio de sesión con Auth0 y Google (OpenID Connect) o GitHub (OAuth 2.0). Cada proveedor aparece solo si sus claves están en `.env`.
- API (`/api/peliculas`, `/api/series`, `/api/temporadas`): access token JWT de Auth0 en `Authorization: Bearer`.
- Cualquier usuario autenticado puede consultar. Para crear, editar o eliminar se exige el permiso `manage:content`.
- El permiso viene en el JWT con Auth0; con Google y GitHub se asigna a los correos verificados de `Admin__Correos`.

| Proveedor | URL de callback |
|---|---|
| Auth0 | `http://localhost:5103/callback` |
| Google | `http://localhost:5103/signin-google` |
| GitHub | `http://localhost:5103/signin-github` |

En Auth0 se necesita:
- Aplicación *Regular Web Application*, con logout `http://localhost:5103/`.
- API con identifier `https://netflixapp-api`, RS256, *Enable RBAC* y *Add Permissions in the Access Token*.
- Permiso `manage:content` asignado a un rol de administrador.

`pruebas/NetflixApp.postman_collection.json` contiene los casos 200, 401, 403 y 404.

## Manejo de errores
- La capa de servicios valida y traduce los errores de PostgreSQL; `ManejadorExcepciones` atiende lo demás.
- La API responde en formato `application/problem+json` con 400, 401, 403, 404, 409 o 500. La interfaz web muestra una página de error.
- Cada respuesta de error queda en el log con su `traceId`, sin tokens ni contraseñas.
- En desarrollo, `/Diagnostico` provoca cada error (requiere entrar con Auth0).

## Observabilidad (Elasticsearch y Kibana)
1. Abrir Docker Desktop y, en la raíz del repositorio, ejecutar `docker compose up -d`.
2. Ejecutar la aplicación. Envía sus logs a `http://localhost:9200` (`Elastic:Url` en `appsettings.Development.json`).
3. Abrir Kibana en http://localhost:5601, menú *Discover*, vista de datos *NetflixApp*.

Consultas de ejemplo:
- Errores: `log.level : "Error"`
- Accesos denegados: `event.action : "acceso_denegado"`
- Una solicitud completa: `http.request.id : "ID"`

Elasticsearch se ejecuta sin contraseña y solo acepta conexiones del propio equipo. Es una configuración de desarrollo. Para detenerlo: `docker compose down`.

## Cambios al esquema
Se agregó `is_deleted` a `movie`, `tv_show` y `season` para el borrado lógico.
