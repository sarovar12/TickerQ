using Microsoft.EntityFrameworkCore;
using TickerQ.Dashboard.DependencyInjection;
using TickerQ.DependencyInjection;
using TickerQ.EntityFrameworkCore.DependencyInjection;
using TickerQImplement.Data;
using TickerQImplement.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);


builder.Services.AddTickerQ(options =>
{
    // options.SetExceptionHandler<MyExceptionHandler>();
    options.AddOperationalStore<ApplicationDbContext> (efOpt =>
    {
        efOpt.UseModelCustomizerForMigrations();
    }); // Enables EF-backed storage
    options.AddDashboard(basePath: "/tickerq-dashboard");
    // options.AddDashboardBasicAuth();
});

builder.Services.AddScoped<IPortfolioService, PortfolioService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseTickerQ();
app.UseHttpsRedirection();

app.Run();