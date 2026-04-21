using SkyRoute.Application.Bookings;
using SkyRoute.Application.Flights;
using SkyRoute.Application.Flights.Pricing;
using SkyRoute.Application.Flights.Providers;
using SkyRoute.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();

// CORS for Angular dev server
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()));

// Provider registry — add new providers here without touching existing ones
builder.Services.AddTransient<IFlightProvider, GlobalAirProvider>();
builder.Services.AddTransient<IFlightProvider, BudgetWingsProvider>();

// Pricing strategies — Strategy pattern, one per provider
builder.Services.AddTransient<IPricingStrategy, GlobalAirPricingStrategy>();
builder.Services.AddTransient<IPricingStrategy, BudgetWingsPricingStrategy>();

builder.Services.AddTransient<FlightSearchService>();
builder.Services.AddTransient<BookingService>();
builder.Services.AddSingleton<IBookingRepository, InMemoryBookingRepository>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors();
app.MapControllers();

app.Run();
