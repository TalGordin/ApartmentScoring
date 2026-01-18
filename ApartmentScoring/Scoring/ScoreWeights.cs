namespace ApartmentScoring.Scoring
{
    public static class ScoreWeights
    {
        private static readonly Dictionary<string, int> weights = new()
        {
            { "Rooms", 10 },
            { "Neighborhood", 15 }
        };
        public static int GetScoreWeight(string name)
        {
            if (weights.TryGetValue(name, out int score))
                return score;

            throw new Exception("Score not found!");
        }
        public static int GetWeightsSum()
        {
            int weightsSum = 0;

            foreach (var weight in weights)
                weightsSum += weight.Value;

            return weightsSum;
        }
    }
}
