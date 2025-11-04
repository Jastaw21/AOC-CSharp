namespace _2020.Solutions;

public class Day9() : Solution("9")
{
    protected override IAnswer Part1()
    {
        var windowLength = 25;
        var preamble = Data.RawData[..windowLength];

        var index = windowLength;
        var start = index - windowLength;
        
        while (index < Data.Lines())
        {
            var relevantLines = Data.RawData[start..index];
            List<long> relevantNumbers = [];
            relevantNumbers.AddRange(relevantLines.Select(long.Parse));
            var target = long.Parse(Data.RawData[index]);
            var matchingPair = Helpers.GetPairThatSum(relevantNumbers, target);

            if (matchingPair.Length == 0) 
                
                
            {
                return new Answer<long>(target,"Part 1");
            }

            index++;
            start++;

        }
        return base.Part1();
    }

    protected override IAnswer Part2()
    {
        var part1Res = Part1() as Answer<long>;
        var targetNumber = part1Res.Value;
        var longData = Data.GetLinesAsLong();

        var rangeStart = 0;
        var rangeEnd = 0;
        for (var startPoint = 0; startPoint < longData.Count-1; startPoint++)
        {
            var endPoint = startPoint + 1;
            var sum = longData[startPoint] + longData[endPoint];
            while (endPoint < longData.Count - 1)
            {
                sum += longData[++endPoint];

                // we've burst
                if (sum > targetNumber)
                {
                    break;
                }

                if (sum == targetNumber)
                {
                    rangeStart = startPoint;
                    rangeEnd = endPoint;
                }


            }
        }

        rangeEnd++;
        var contiguousRange = longData[rangeStart..rangeEnd];
        contiguousRange.Sort();



        return new Answer<long>(contiguousRange[0] + contiguousRange[^1],"Part 2");
    }
}