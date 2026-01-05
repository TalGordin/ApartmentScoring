using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApartmentScoring.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Apartments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Link = table.Column<string>(type: "TEXT", nullable: false),
                    Neighborhood = table.Column<string>(type: "TEXT", nullable: false),
                    Address = table.Column<string>(type: "TEXT", nullable: true),
                    Rooms = table.Column<decimal>(type: "TEXT", nullable: false),
                    Size = table.Column<decimal>(type: "TEXT", nullable: true),
                    RentPrice = table.Column<decimal>(type: "TEXT", nullable: true),
                    HOA = table.Column<decimal>(type: "TEXT", nullable: true),
                    PropertyTax = table.Column<decimal>(type: "TEXT", nullable: true),
                    Floor = table.Column<int>(type: "INTEGER", nullable: true),
                    Elevator = table.Column<bool>(type: "INTEGER", nullable: true),
                    Furnished = table.Column<bool>(type: "INTEGER", nullable: true),
                    Parking = table.Column<int>(type: "INTEGER", nullable: true),
                    Balcony = table.Column<bool>(type: "INTEGER", nullable: true),
                    Shopping = table.Column<bool>(type: "INTEGER", nullable: true),
                    PublicTransport = table.Column<bool>(type: "INTEGER", nullable: true),
                    Shelter = table.Column<bool>(type: "INTEGER", nullable: true),
                    PetsAllowed = table.Column<bool>(type: "INTEGER", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Apartments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NeighborhoodRatings",
                columns: table => new
                {
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Rating = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NeighborhoodRatings", x => x.Name);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Apartments");

            migrationBuilder.DropTable(
                name: "NeighborhoodRatings");
        }
    }
}
