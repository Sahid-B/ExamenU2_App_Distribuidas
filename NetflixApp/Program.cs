using Microsoft.EntityFrameworkCore;
using NetflixApp.Configuracion;
using NetflixApp.Data;
using NetflixApp.Errores;
using NetflixApp.Observabilidad;
using NetflixApp.Seguridad;
using NetflixApp.Servicios;

ArchivoEnv.Cargar(Path.Combine(Directory.GetCurrentDirectory(), ".env"));

var builder = WebApplication.CreateBuilder(args);
builder.AddObservabilidad();

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<NetflixContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSeguridad(builder.Configuration);
builder.Services.AddCatalogo();
builder.Services.AddScoped<IRegistroSerieServicio, RegistroSerieServicio>();
builder.Services.AddManejoErrores();

var app = builder.Build();

app.UseMiddleware<RegistroSolicitudes>();
app.UseManejoErrores();
if (!app.Environment.IsDevelopment()) app.UseHsts();

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();