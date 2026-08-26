using BusinessLayerAPI;
using BusinessLayerAPI.Services;
using DataLayerAPI.EF;
using DataLayerAPI.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddScoped<ResturantRepo>();
builder.Services.AddScoped<EmployeeRepo>();
builder.Services.AddScoped<RequestRepo>();

builder.Services.AddScoped<ResturantService>();
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<RequestService>();

builder.Services.AddDbContext<ZeroHungerContext>(opt=>
opt.UseSqlServer(builder.Configuration.GetConnectionString("DbCon")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
