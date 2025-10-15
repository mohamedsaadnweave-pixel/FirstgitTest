using Microsoft.EntityFrameworkCore;
using SuperHeroAPI.Data;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
//builder.Services.AddDbContext<SuperHeroAPIContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("SuperHeroAPIContext") ?? throw new InvalidOperationException("Connection string 'SuperHeroAPIContext' not found.")));

// Add services to the container.
builder.Services.AddDbContext<AppDbcontext>(op =>
op.UseSqlServer(builder.Configuration.GetConnectionString("myCon")));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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
