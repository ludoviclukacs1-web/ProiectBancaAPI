using Microsoft.EntityFrameworkCore;
using ProiectBanca.Data;
using ProiectBanca.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

builder.Services.AddScoped<IServiceUtilizatori, ServiceUtilizatori>();
builder.Services.AddDbContext<UtilizatorContext>(opt => opt.UseSqlite("data source = utilizator.db"));

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();



app.Run();

