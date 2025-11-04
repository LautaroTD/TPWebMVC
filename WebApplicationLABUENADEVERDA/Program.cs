using Microsoft.EntityFrameworkCore;
using WebApplicationLABUENADEVERDA.Models;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddControllersWithViews();
//Esta parte es importante, te permite usar todo lo que dice "context", osea, interactuar con la base de datos
builder.Services.AddDbContext<ctDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddRazorPages();
builder.Services.AddAuthentication(options => { options.DefaultScheme = "MyCookieAuth"; })
    .AddCookie("MyCookieAuth", options =>
    {
        options.Cookie.Name = "MyCookieAuth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;  // O None si es necesario, según contexto
        options.Cookie.SecurePolicy = CookieSecurePolicy.None; // Para localhost / HTTP
        options.LoginPath = "/Sesion/Login";
        options.AccessDeniedPath = "/Home/Denegado";
    });

// Configurar la autorización
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy =>
    {
        policy.RequireRole( 
            "AdministradorDePublicadoresCreador",
            "AdministradorDePublicadoresEditor",
            "AdministradorDePublicadoresEliminador",
            "AdministradorDePublicacionesCreador",
            "AdministradorDePublicacionesEditor",
            "AdministradorDePublicacionesEliminador");
    });
    options.AddPolicy("CreatePublicacionesDefaultPolicy", policy =>
    {
        policy.RequireRole("PublicadorCreador");
    });
    options.AddPolicy("CreatePublicacionesSuperiorPolicy", policy =>
    {
        policy.RequireRole("AdministradorDePublicacionesCreador");
    });
    options.AddPolicy("EditarPublicacionesPolicy", policy =>
    {
        policy.RequireRole("PublicadorEditor");
    });
});
//Nota: Si usas polici.RequireClaim, los strings seran para la Claim CLAIM, no para la claim ROLE, tenes que usar RequireRole para el ROLE.

//CreateUserPolicy
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CreateUserPolicy", policy =>
    {
        policy.RequireRole(
            "AdministradorDePublicadoresCreador");
    });
});

//EditUserPolicy
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("DeleteUserPolicy", policy =>
    {
        policy.RequireRole(
            "AdministradorDePublicadoresEditor");
    });
});

//DeleteUserPolicy
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("DeleteUserPolicy", policy =>
    {
        policy.RequireRole(
            "AdministradorDePublicadoresEliminador");
    });
});

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
