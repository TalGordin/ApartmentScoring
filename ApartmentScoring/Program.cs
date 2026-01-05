using ApartmentScoring.Data;
using ApartmentScoring.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();
builder.Services.AddDbContext<ApartmentContext>(options =>
    options.UseSqlite("Data Source=apartments.db"));
builder.Services.AddScoped<ApartmentService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ensure DB is created
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApartmentContext>();
    db.Database.EnsureCreated(); // <<< important
}

// Seed test apartment
using (var scope = app.Services.CreateScope())
{
    var service = scope.ServiceProvider.GetRequiredService<ApartmentService>();

    var logger = scope.ServiceProvider
    .GetRequiredService<ILogger<Program>>();

    var apt = new Apartment
    {
        Link = "https://www.madlan.co.il/listings/Q48YNpkHYaR?dealType=rent",
        Neighborhood = "רסקו ב",
        Rooms = 4,
        Size = 100,
        RentPrice = 4700,
        Floor = 2,
        Elevator = true,
        Furnished = false,
        Parking = ParkingType.Deeded,
        Balcony = false,
        PetsAllowed = true,
        Shopping = true,
        PublicTransport = true,
        PostedAt = DateTime.Parse("2026-01-06")
    };

    try
    {
        await service.AddOrUpdateApartment(apt);
        logger.LogInformation("Added test apartment!");
    }
    catch (Exception ex)
    {
        logger.LogError($"Error adding apartment: {ex}");
    }
}

// HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
