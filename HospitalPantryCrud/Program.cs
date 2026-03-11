using HospitalPantryCrud.Bussiness.Interfaces.IRepositories;
using HospitalPantryCrud.Bussiness.Services;
using HospitalPantryCrud.Data.Contexts;
using HospitalPantryCrud.Data.Repositories;
using HospitalPantryCrud.HospitalPantryCrud.Bussiness.Interfaces.IServices;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default");

builder.Services.AddDbContext<HospitalContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});

builder.Services.AddScoped<IPantryRepository, PantryRepository>();
builder.Services.AddScoped<IPantryService, PantryService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();