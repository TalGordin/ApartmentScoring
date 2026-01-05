using ApartmentScoring.Models;
using Microsoft.EntityFrameworkCore;

namespace ApartmentScoring.Data
{
    public class ApartmentService
    {
        private readonly ApartmentContext context;

        public ApartmentService(ApartmentContext context)
        {
            this.context = context;
        }

        public async Task AddOrUpdateApartment(Apartment newApartment)
        {
            newApartment.AptId = generateAptId(newApartment);
            var existing = await context.Apartments.FirstOrDefaultAsync(a => a.AptId == newApartment.AptId);

            if (existing == null)
                context.Apartments.Add(newApartment);
            else
                if (newApartment.PostedAt > existing.PostedAt)
                    updateApartment(existing, newApartment);

            await context.SaveChangesAsync();
        }

        private void updateApartment(Apartment existingApartment, Apartment newApartment)
        {
            existingApartment.Link = newApartment.Link;
            existingApartment.Neighborhood = newApartment.Neighborhood;
            existingApartment.Address = newApartment.Address;
            existingApartment.Rooms = newApartment.Rooms;
            existingApartment.Size = newApartment.Size;
            existingApartment.RentPrice = newApartment.RentPrice;
            existingApartment.HOA = newApartment.HOA;
            existingApartment.PropertyTax = newApartment.PropertyTax;
            existingApartment.Floor = newApartment.Floor;
            existingApartment.Elevator = newApartment.Elevator;
            existingApartment.Furnished = newApartment.Furnished;
            existingApartment.Parking = newApartment.Parking;
            existingApartment.Balcony = newApartment.Balcony;
            existingApartment.Shopping = newApartment.Shopping;
            existingApartment.PublicTransport = newApartment.PublicTransport;
            existingApartment.Shelter = newApartment.Shelter;
            existingApartment.PetsAllowed = newApartment.PetsAllowed;
            existingApartment.PhoneNumber = newApartment.PhoneNumber;
            existingApartment.PostedAt = newApartment.PostedAt;
        }

        private static string generateAptId(Apartment apt)
        {
            // Normalize strings: trim, lowercase
            var neighborhood = apt.Neighborhood != null ? apt.Neighborhood.Trim().ToLower() : "NA";
            var address = apt.Address != null ? apt.Address.Trim().ToLower() : "NA";
            var floor = apt.Floor.HasValue ? apt.Floor.Value.ToString() : "NA";
            var rooms = apt.Rooms.ToString();
            var size = apt.Size.HasValue ? apt.Size.Value.ToString() : "NA";

            return $"{neighborhood}_{address}_{floor}_{rooms}_{size}";
        }
    }

}
