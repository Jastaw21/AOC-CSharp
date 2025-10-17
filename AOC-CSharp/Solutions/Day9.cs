namespace _2020.Solutions;

public class Day9() : Solution("9")
{
    protected override long Part1()
    {
        var windowLength = 25;
        var preamble = data.RawData[..windowLength];

        var index = windowLength;
        var start = index - windowLength;
        
        while (index < data.Lines())
        {
            var relevantLines = data.RawData[start..index];
            List<long> relevantNumbers = [];
            relevantNumbers.AddRange(relevantLines.Select(long.Parse));
            long target = long.Parse(data.RawData[index]);
            long[] matchingPair = Helpers.GetPairThatSum(relevantNumbers, target);

            if (matchingPair.Length == 0) 
                
                
            {
                return target;
            }

            index++;
            start++;

        }
        return base.Part1();
    }

    protected override long Part2()
    {
        return base.Part2();
    }
}