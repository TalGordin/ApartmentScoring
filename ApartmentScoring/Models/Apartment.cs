using System.ComponentModel.DataAnnotations;

namespace ApartmentScoring.Models
{
    public enum ParkingType
    {
        None = 0,
        Shared = 1,
        Deeded = 2
    }

    public class Apartment
    {
        [Key]
        public int RowId { get; set; }
        public string AptId { get; set; } = null!;
        public string Link { get; set; } = null!;
        public DateTime PostedAt { get; set; }
        public string City { get; set; } = null!;
        public string Neighborhood { get; set; } = null!;
        public string? Address { get; set; }
        public double Rooms { get; set; }
        public double? Size { get; set; }
        public double? RentPrice { get; set; }
        public double? HOA { get; set; }
        public double? PropertyTax { get; set; }
        public int? Floor { get; set; }
        public bool? Elevator { get; set; }
        public bool? Furnished { get; set; }
        public ParkingType? Parking { get; set; }
        public bool? Balcony { get; set; }
        public bool? Shopping { get; set; }
        public bool? PublicTransport { get; set; }
        public bool? Shelter { get; set; }
        public bool? PetsAllowed { get; set; }
        public string? PhoneNumber { get; set; }
    }
}
