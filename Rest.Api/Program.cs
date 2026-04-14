using Rest.Application.Config;
using System.Reflection;
using Rest.Infrastructure.Config;
using Rest.Application.Config;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

//var config = builder.Configuration.GetSection("Configuration").Get<ConfigurationDTO>()!;

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());

builder.Services.AddRepositoryBuilders(builder.Configuration); // Infraestructura
builder.Services.AddApplicationBuilders(); // Aplicación

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
