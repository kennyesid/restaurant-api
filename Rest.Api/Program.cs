using Rest.Application.Config;
using Rest.Infrastructure.Repositories.Config;
using Rest.Infrastructure.Presenters.Config;
using Rest.Api.Services;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File(
        path: "C:/restaurante-logs/restapi-.txt", 
        rollingInterval: RollingInterval.Day,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
    )
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();
// CORS: Permitir todo (solo para pruebas)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<PrinterService>();
builder.Services.AddPresenterBuilders();
builder.Services.AddRepositoryBuilders(builder.Configuration);
builder.Services.AddApplicationBuilders();

var app = builder.Build();

// Orden correcto:
app.UseCors("AllowAll"); // Siempre antes de MapControllers

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();




//using Rest.Application.Config;
//using Rest.Infrastructure.Repositories.Config;
//using Rest.Infrastructure.Presenters.Config;
//using Rest.Api.Services;

//var builder = WebApplication.CreateBuilder(args);

//const string MisOrigenesPermitidos = "_misOrigenesPermitidos";

//var origenesConfigurados = builder.Configuration
//    .GetSection("CorsSettings:AllowedOrigins")
//    .Get<string[]>() ?? Array.Empty<string>();

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy(name: MisOrigenesPermitidos,
//                      policy =>
//                      {
//                          // Pasamos el arreglo de URLs dinámicamente
//                          policy.WithOrigins(origenesConfigurados)
//                                .AllowAnyHeader()
//                                .AllowAnyMethod();
//                      });
//});

////builder.Services.AddCors(options =>
////{
////    options.AddPolicy(name: MisOrigenesPermitidos,
////                      policy =>
////                      {
////                          policy.WithOrigins("http://localhost:5173", "http://localhost:3000", "https://restaurant-web-murex-eight.vercel.app")
////                                .AllowAnyHeader() 
////                                .AllowAnyMethod(); 
////                      });
////});

//builder.Services.AddControllers();
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//builder.Services.AddSingleton<PrinterService>();

//builder.Services.AddPresenterBuilders();
//builder.Services.AddRepositoryBuilders(builder.Configuration); 
//builder.Services.AddApplicationBuilders(); 

//var app = builder.Build();

//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}
//app.UseHttpsRedirection();

//app.UseCors(MisOrigenesPermitidos);

//app.UseAuthorization();

//app.MapControllers();

//app.Run();
