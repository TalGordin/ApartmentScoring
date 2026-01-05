using ApartmentScoring.Models;
using Microsoft.EntityFrameworkCore;

namespace ApartmentScoring.Data
{
    public class ApartmentService
    {
        private readonly ApartmentContext _context;

        public ApartmentService(ApartmentContext context)
        {
            _context = context;
        }

        public async void AddOrUpdateApartment(Apartment newApartment)
        {
            var existing = await _context.Apartments.FirstOrDefaultAsync(a => a.AptId == newApartment.AptId);

            if (existing == null)
                _context.Apartments.Add(newApartment);
            else 
                if (newApartment.PostedAt > existing.PostedAt)
                    updateApartment(existing, newApartment);

            await _context.SaveChangesAsync();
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
    }

}
