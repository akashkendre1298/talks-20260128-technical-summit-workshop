using Microsoft.OpenApi.Models;
using Workshop.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Copilot Workshop API", Version = "v1" });
});

// Deliberately simplistic DI: store is singleton and mutable (refactoring target).
builder.Services.AddSingleton<FakeOrderStore>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();

// For integration testing
public partial class Program { }
