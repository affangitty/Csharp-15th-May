using ConsoleApp.Data;
using ConsoleApp.Interfaces;
using ConsoleApp.Presentation;
using ConsoleApp.Repositories;
using ConsoleApp.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Configuration
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables();

var connectionString = builder.Configuration.GetConnectionString("Library")
                       ?? throw new InvalidOperationException("Configure ConnectionStrings:Library in appsettings.json.");

builder.Services.AddDbContext<LibraryDbContext>(options =>
{
    options.UseNpgsql(connectionString, npgsql =>
    {
        npgsql.MigrationsHistoryTable("__ef_migrations_history", "public");
        npgsql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(2), null);
    });
    options.UseSnakeCaseNamingConvention();
});

builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IBookCatalogRepository, BookCatalogRepository>();
builder.Services.AddScoped<IBorrowingRepository, BorrowingRepository>();
builder.Services.AddScoped<IFineRepository, FineRepository>();
builder.Services.AddScoped<IReportRepository, ReportRepository>();

builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IBookCatalogService, BookCatalogService>();
builder.Services.AddScoped<IBorrowingService, BorrowingService>();
builder.Services.AddScoped<IFineService, FineService>();
builder.Services.AddScoped<IReportService, ReportService>();

builder.Services.AddSingleton<MainMenu>();

using var app = builder.Build();

Console.WriteLine("Ensure PostgreSQL is running and scripts/functions.sql has been applied for DB-side reports.");
await app.Services.GetRequiredService<MainMenu>().RunAsync(CancellationToken.None);
