using ApartmentScoring.Models;
using ApartmentScoring.Scoring;
using Microsoft.EntityFrameworkCore;

namespace ApartmentScoring.Data
{
    public class DatabaseService
    {
        private readonly DatabaseContext context;

        public DatabaseService(DatabaseContext context)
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
            var city = apt.City != null ? apt.City.Trim().ToLower() : "NA";
            var neighborhood = apt.Neighborhood != null ? apt.Neighborhood.Trim().ToLower() : "NA";
            var address = apt.Address != null ? apt.Address.Trim().ToLower() : "NA";
            var floor = apt.Floor.HasValue ? apt.Floor.Value.ToString() : "NA";
            var rooms = apt.Rooms.ToString();
            var size = apt.Size.HasValue ? apt.Size.Value.ToString() : "NA";

            return $"{city}_{neighborhood}_{address}_{floor}_{rooms}_{size}";
        }

        private async Task<Apartment> getApartment(int id)
        {
            var apartment = await context.Apartments.FirstOrDefaultAsync(a => a.RowId == id);

            if (apartment == null)
                throw new Exception("Apartment not found!");
            return apartment;
        }

        private async Task calculateApartmentGradeAsync(Apartment apt)
        {
            //int roomsGrade = RoomsScore.GetScore(apt.Rooms);
            //int roomsGradeWeight = ScoreWeights.GetScoreWeight("Rooms");

            //int neighborhoodGrade = await getNeighborhoodWeightAsync(apt.Neighborhood);
            //int neighborhoodGradeWeight = ScoreWeights.GetScoreWeight("Neighborhood");



        }
        private async Task<int> getNeighborhoodWeightAsync(string neighborhoodName)
        {
            var rating = await context.NeighborhoodRatings.FirstOrDefaultAsync(a => a.Name == neighborhoodName);

            if (rating == null)
                throw new Exception("Neighborhood not found!");

            return rating.Rating;
        }
        public async Task AddParam(Param newParam)
        {
            var exists = await context.Params.FirstOrDefaultAsync(a => a.Name == newParam.Name);

            if (exists != null)
                throw new Exception("Parameter already exists! Did you mean to update it?");

            context.Params.Add(newParam);
            context.SaveChanges();
        }

        public async Task AddParam(string Name, double NewValue)
        {
            var exists = await context.Params.FirstOrDefaultAsync(a => a.Name == Name);

            if (exists != null)
                throw new Exception("Parameter already exists! Did you mean to update it?");

            Param newParam = new Param { Name = Name, Value = NewValue };

            context.Params.Add(newParam);
            context.SaveChanges();
        }

        public async void UpdateParam(string Name, double NewValue)
        {
            var param = await context.Params.FirstOrDefaultAsync(a => a.Name == Name);

            if (param == null)
                throw new Exception("Parameter not found! Did you mean to add a new one?");

            param.Value = NewValue;
            await context.SaveChangesAsync();
        }

        public async Task GetParam(string Name)
        {

        }
    }

}
