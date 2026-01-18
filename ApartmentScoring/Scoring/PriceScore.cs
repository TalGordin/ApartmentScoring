using ApartmentScoring.Models;

namespace ApartmentScoring.Scoring
{
    public class PriceScore : Score
    {
        private const double MaxScore = 100.0;
        private const double OutsideRangeMaxScore = 40.0;
        private const double InsideRangeBonus = 60.0;

        private static readonly int minPrice = 3500;
        private static readonly int maxPrice = 6000;

        private readonly Dictionary<string, double> rules;

        public PriceScore(int weight, Dictionary<string, double> rules) : base(weight) 
        {
            this.rules = rules;
        }

        public override double GetScore(Apartment apt)
        {
            double rentPrice = apt.RentPrice.GetValueOrDefault(0);
            double hoa = apt.HOA.GetValueOrDefault(0);
            double propertyTax = apt.PropertyTax.GetValueOrDefault(0);

            double totalPrice = rentPrice + hoa + propertyTax;

            if (totalPrice < minPrice)
                return OutsideRangeMaxScore * (totalPrice / (double)minPrice);

            if (totalPrice > maxPrice)
                return OutsideRangeMaxScore * (maxPrice / (double)totalPrice);

            double normalized =
                (double)(totalPrice - minPrice) / (maxPrice - minPrice);

            return OutsideRangeMaxScore + InsideRangeBonus * (1 - normalized);
        }
    }
}
