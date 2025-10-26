using Zooplanet.Models.Entities;
using Zooplanet.Repositories;
using Zooplanet.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddMvc();

builder.Services.AddDbContext<AnimalesContext>();
builder.Services.AddScoped(typeof(Repository<>), typeof(Repository<>));
builder.Services.AddScoped<ClasesService>();
builder.Services.AddScoped<EspeciesService>();

var app = builder.Build();

app.MapControllerRoute(
  name: "areas",
  pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);
app.MapDefaultControllerRoute();
app.UseStaticFiles();

app.Run();