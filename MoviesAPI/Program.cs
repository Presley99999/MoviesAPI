using Microsoft.Data.SqlClient;
using System.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddScoped<IDbConnection>(x =>
    new SqlConnection(
        builder.Configuration.GetConnectionString("MoviesAdminContext")));

var app = builder.Build();

app.UseCors("ReactApp");

app.MapControllers();

app.Run();