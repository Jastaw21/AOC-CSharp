using System.Numerics;

namespace _2020;


public static class Helpers
{
    public static T[] GetPairThatSum<T>(List<T> candidates, T target) where T : INumber<T>
    {

        for (var first = 0; first < candidates.Count; first++)
        {
            var remainingSum = target - candidates[first];

            for (var second = 0; second < candidates.Count; second++)
            {
                if (first == second)
                {
                    continue; // cant match with itself, but can match with the same number in a different location
                }
                if (candidates[second] == remainingSum)
                {
                    return [candidates[first], candidates[second]];
                }
            }
        }

        return [];
    }
}