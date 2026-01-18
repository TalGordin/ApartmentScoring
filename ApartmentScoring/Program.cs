using ApartmentScoring.Data;
using ApartmentScoring.Models;
using ApartmentScoring.Scoring;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();
builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseSqlite("Data Source=apartments.db"));
builder.Services.AddScoped<DatabaseService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ensure DB is created
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
    db.Database.EnsureCreated(); // <<< important
}

// Seed test apartment
using (var scope = app.Services.CreateScope())
{
    var service = scope.ServiceProvider.GetRequiredService<DatabaseService>();

    var logger = scope.ServiceProvider
    .GetRequiredService<ILogger<Program>>();

    //var apt = new Apartment
    //{
    //    Link = "https://www.madlan.co.il/listings/Q48YNpkHYaR?dealType=rent",
    //    Neighborhood = "רסקו א",
    //    Rooms = 4,
    //    Size = 100,
    //    RentPrice = 4700,
    //    Floor = 2,
    //    Elevator = true,
    //    Furnished = false,
    //    Parking = ParkingType.Deeded,
    //    Balcony = false,
    //    PetsAllowed = true,
    //    Shopping = true,
    //    PublicTransport = true,
    //    PostedAt = DateTime.Parse("2026-01-05")
    //};

    //try
    //{
    //    await service.AddOrUpdateApartment(apt);
    //    logger.LogInformation("Added test apartment!");
    //}
    //catch (Exception ex)
    //{
    //    logger.LogError($"Error adding apartment: {ex}");
    //}



    //Param[] Params = { 
    //    new Param { Name = "MaxPrice", Value = 6000}, 
    //    new Param { Name = "MinPrice", Value = 3500 }, 
    //    new Param { Name = "MinRooms", Value = 3 }, 
    //    new Param { Name = "MaxRooms", Value = 4 } 
    //};

    //try
    //{
    //    foreach (var param in Params)
    //        service.AddParam(param);
    //    logger.LogInformation("Added new parameters!");
    //}
    //catch (Exception ex)
    //{
    //    logger.LogError($"Error adding parameter: {ex}");
    //}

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
