using Microsoft.EntityFrameworkCore;
using MinhaApi.Data;
using MinhaApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Carrega o arquivo .env do diretório pai
DotNetEnv.Env.Load("../.env");

// Lê a string de conexão padrão e injeta a senha de forma dinâmica e segura
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?.Replace("{SA_PASSWORD}", Environment.GetEnvironmentVariable("SA_PASSWORD"));

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddScoped<IUsuarioSaldoService, UsuarioSaldoService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Adiciona suporte ao MVC
builder.Services.AddControllersWithViews();
// builder.Services.AddControllers(); // Para apenas APIs sem View

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Produtos}/{action=Index}/{id?}");
// app.MapControllers(); // Para apenas APIs sem View
app.Run();
