using Microsoft.EntityFrameworkCore;
using OscarFilmeApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// EF In-Memory
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseInMemoryDatabase("OscarDb"));

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();