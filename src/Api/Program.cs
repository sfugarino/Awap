using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Wap.Application.Interfaces;
using Wap.Infrastructure.Data;
using Wap.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.OpenApi; 
using Scalar.AspNetCore;
using Wap.Application.Commands.Products;
using Wap.Application.Queries.Products;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

// Config\ure Serilog
builder.Services.AddSerilog();

// Add services to the container
builder.Services.AddFastEndpoints();
builder.Services.AddOpenApi();


// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories & Services
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IDbContext, IDbContext>(sp => sp.GetRequiredService<AppDbContext>());

// MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly)
       .RegisterServicesFromAssembly(typeof(CreateProductCommand).Assembly)
       .RegisterServicesFromAssembly(typeof(GetProductQuery).Assembly)
       .RegisterServicesFromAssembly(typeof(UpdateProductCommand).Assembly));

// Validators
builder.Services.AddValidatorsFromAssembly(typeof(Wap.Application.Validators.CreateProductCommandValidator).Assembly);

builder.Services.AddHealthChecks();

var app = builder.Build();

// Configure the HTTP request pipeline
//if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference();
}

app.UseSerilogRequestLogging();
app.UseFastEndpoints();
app.MapHealthChecks("/health");
app.MapHealthChecks("/health/ready");

app.Run();
