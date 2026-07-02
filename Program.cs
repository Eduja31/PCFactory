using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using PryFactory.Data;
using PryFactory.Models.Entities;
using PryFactory.Services;
using PryFactory.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// DB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Autenticación por Cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

// Services
//builder.Services.AddScoped<ProductoService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IVentaService, VentaService>();
builder.Services.AddScoped<IReporteService, ReporteService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddControllersWithViews();


var app = builder.Build();

// Auto-migrate en desarrollo
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();   // Actualiza automáticamente la BD

    // ==================== SEED DATA ====================

    if (!db.Categorias.Any())
    {
        db.Categorias.AddRange(new List<Categoria>
        {
            new Categoria { Nombre = "Laptops", Descripcion = "Computadoras portátiles" },
            new Categoria { Nombre = "Celulares", Descripcion = "Teléfonos móviles" },
            new Categoria { Nombre = "Accesorios", Descripcion = "Cargadores, mouse, etc." },
            new Categoria { Nombre = "Monitores", Descripcion = "Pantallas" },
            new Categoria { Nombre = "Impresoras", Descripcion = "Impresoras y escáneres" }
        });
        await db.SaveChangesAsync();
        Console.WriteLine("Categorías iniciales creadas");
    }
    // Seed Admin por defecto
    var usuarioService = scope.ServiceProvider.GetRequiredService<IUsuarioService>();
    if (!await usuarioService.ExisteAdminAsync())
    {
        await usuarioService.CrearAdminAsync("admin", "admin123", "Administrador Principal");
        Console.WriteLine("Usuario admin creado: admin / admin123");
    }
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication(); //ANTES de Authorization
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();