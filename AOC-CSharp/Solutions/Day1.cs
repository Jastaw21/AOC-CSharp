namespace _2020.Solutions;

public struct MatchingPair()
{
    public int Value1 = -1;
    public int Value2 = -1;
}

public class Day1() : Solution("1")
{
    private MatchingPair GetPairThatSumTo(int targetSum)
    {
        MatchingPair returnValue;

        foreach (var value in Data.RawData)
        {
            var remainingSum = targetSum - int.Parse(value);

            foreach (var otherValue in Data.RawData)
            {
                if (int.Parse(otherValue) == remainingSum)
                {
                    returnValue.Value1 = int.Parse(value);
                    returnValue.Value2 = int.Parse(otherValue);
                    return returnValue;
                }
            }
        }

        returnValue.Value1 = -1;
        returnValue.Value2 = -1;
        return returnValue;
    }

    protected override IAnswer Part1()
    {
        foreach (var value in Data.RawData)
        {
            var remainingSum = 2020 - int.Parse(value);

            foreach (var otherValue in Data.RawData)
            {
                if (int.Parse(otherValue) != remainingSum) continue;
                
                Console.WriteLine("Val {0}, Other Val {1}", value, otherValue);
                var returnValue = int.Parse(value) * int.Parse(otherValue);
                return new Answer<int>(returnValue,"Part 1");
            }
        }

        return base.Part1();
    }

    protected override IAnswer Part2()
    {
        foreach (var value in Data.RawData)
        {
            var remainingSum = 2020 - int.Parse(value);
            var mp = GetPairThatSumTo(remainingSum);

            if (mp.Value1 != -1 && mp.Value2 != -1)
            {
                var returnValue = int.Parse(value) * mp.Value1 * mp.Value2;
                return new Answer<int>(returnValue,"Part 2"); 
            }
        }

        return base.Part2();
    }
}