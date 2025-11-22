using Mercado_libre.API.PremiumOrder.Application.Internal.Command;
using Mercado_libre.API.PremiumOrder.Domain.Repositories;
using Mercado_libre.API.PremiumOrder.Domain.Services.Command;
using Mercado_libre.API.PremiumOrder.Infrastructure.presistence.EFC.Repositories;
using Mercado_libre.API.Shared.Domain.Repositories;
using Mercado_libre.API.Shared.Infrastructure.Interfaces.ASP.Configuration.Extensions;
using Mercado_libre.API.Shared.Infrastructure.Persistence.EFC;
using Mercado_libre.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.Conventions.Add(new RouteTokenTransformerConvention(new KebabCaseParameterTransformer()));
}); 
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(options => options.EnableAnnotations());

// add connection database
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    if (connectionString is null)
        throw new Exception("Database connection string not found.");

    options.UseMySQL(connectionString, mySqlOptions =>
        {
            mySqlOptions.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
        })
        .UseSnakeCaseNamingConvention()
        .LogTo(Console.WriteLine, LogLevel.Information)
        .EnableSensitiveDataLogging()
        .EnableDetailedErrors();
});

//add Dependencies 
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IPremiumOrderRepository, PremiumOrderRepository>();
builder.Services.AddScoped<IPremiumOrderCommandService, PremiumOrderCommandService>();


var app = builder.Build();

// Verify Database Creation
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();