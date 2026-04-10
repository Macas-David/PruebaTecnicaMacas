using Cine.Contexts;
using Cine.Repository;
using Cine.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var Cors = "Cors";
// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var connectString = builder.Configuration.GetConnectionString("ConnectionDataB");
builder.Services.AddDbContext<CineContext>(options => options.UseSqlServer(connectString));



builder.Services.AddCors(options =>
{
    options.AddPolicy(name: Cors,
    builder =>
    {
        builder.WithOrigins("*");
        builder.AllowAnyMethod();
        builder.AllowAnyHeader();
        builder.AllowAnyOrigin();
    });
});

builder.Services.AddScoped<IPeliculaServicio, PeliculaServicio>();
builder.Services.AddScoped<ISalaCineServ, SalaCineServicio>();
builder.Services.AddScoped<IPeliculaRep, PeliculaRep>();
builder.Services.AddScoped<ISalaCineRep, SalaCineRep>();




var app = builder.Build();
app.UseCors(Cors);


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
