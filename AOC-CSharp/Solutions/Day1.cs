namespace _2020.Solutions;

public struct MatchingPair()
{
    public int Value1 = -1;
    public int Value2 = -1;
}

public class Day1() : Solution("1")
{
    private MatchingPair GetPairThatSumTo(int TargetSum)
    {
        MatchingPair returnValue;

        foreach (var value in data.RawData)
        {
            var remainingSum = TargetSum - int.Parse(value);

            foreach (var otherValue in data.RawData)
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

    protected override long Part1()
    {
        foreach (var value in data.RawData)
        {
            var remainingSum = 2020 - int.Parse(value);

            foreach (var otherValue in data.RawData)
            {
                if (int.Parse(otherValue) == remainingSum)
                {
                    Console.WriteLine("Val {0}, Other Val {1}", value, otherValue);
                    return int.Parse(value) * int.Parse(otherValue);
                }
            }
        }

        return base.Part1();
    }

    protected override long Part2()
    {
        foreach (var value in data.RawData)
        {
            var remainingSum = 2020 - int.Parse(value);
            var mp = GetPairThatSumTo(remainingSum);

            if (mp.Value1 != -1 && mp.Value2 != -1)
            {
                return int.Parse(value) * mp.Value1 * mp.Value2;
            }
        }

        return base.Part2();
    }
}