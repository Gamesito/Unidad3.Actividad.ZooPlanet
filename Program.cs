using MySqlConnector;
using Unidad_3___Actividad.Models.Entities;
using Unidad_3___Actividad.Repositories;
using Unidad_3___Actividad.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMvc();

builder.Services.AddDbContext<AnimalesContext>();
builder.Services.AddScoped<ClasesService>();
builder.Services.AddScoped<EspeciesService>();
builder.Services.AddScoped(typeof(Repository<>), typeof(Repository<>));

var app = builder.Build();


app.MapControllerRoute(
  name: "areas",
  pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

app.MapAreaControllerRoute(
    name: "default",
    areaName: "Usuario",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

//app.MapDefaultControllerRoute();

app.UseStaticFiles();

app.Run();
