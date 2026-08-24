using DataAccessLayerAPI.EF;
using Microsoft.EntityFrameworkCore;
using DataAccessLayerAPI.Repositoy;
using BusinessLogicLayerAPI;
using BusinessLogicLayerAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddScoped<ProductRepo>();
builder.Services.AddScoped<CustomerRepo>();
builder.Services.AddScoped<OrderRepo>();
builder.Services.AddScoped<ProductOrderRepo>();

builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<OrderService>();


builder.Services.AddDbContext<InventoryDbContext>(opt=>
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
