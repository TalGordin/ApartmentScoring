using ApartmentScoring.Models;

namespace ApartmentScoring.Scoring
{
    public abstract class Score
    {
        private int weight { get; }
        public Score(int weight)
        {
            this.weight = weight;
        }
        public abstract double GetScore(Apartment apt);
        public double GetWeightedScore(Apartment apt)
        {
            return weight * GetScore(apt);
        }
    }
}
