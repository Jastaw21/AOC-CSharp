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
            var target = long.Parse(data.RawData[index]);
            var matchingPair = Helpers.GetPairThatSum(relevantNumbers, target);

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
        var targetNumber = Part1();
        var longData = data.GetLinesAsLong();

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



        return contiguousRange[0] + contiguousRange[^1];
    }
}