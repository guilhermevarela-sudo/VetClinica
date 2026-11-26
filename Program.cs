using VetClinica.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
// Singleton: os dados ficam em memória enquanto a aplicação estiver rodando
builder.Services.AddSingleton<DadosService>();

var app = builder.Build();
app.UseRouting();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
