using ApartmentScoring.Models;

namespace ApartmentScoring.Scoring
{
    public class RoomsScore : Score
    {
        private readonly Dictionary<string, double> rules;
        //    = new()
        //{
        //    { "3", 75 },
        //    { "3.5", 100 },
        //    { "4", 85 }
        //};

        public RoomsScore(int weight, Dictionary<string, double> rules) : base(weight) 
        {
            this.rules = rules;
        }

        public override double GetScore(Apartment apt)
        {
            double rooms = apt.Rooms;

            if (rules.TryGetValue(rooms, out int score))
                return score;

            return 0;
        }
    }
}
