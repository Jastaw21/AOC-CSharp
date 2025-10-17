namespace _2020.Solutions;

public class Day5() : Solution("5")
{
    private int GetRow(string binaryString)
    {
        var max = 127;
        var min = 0;
        var currentChar = 0;

        var relevantRange = binaryString[..7];
        while (currentChar < relevantRange.Length && relevantRange[currentChar] is 'F' or 'B')
        {
            var range = max - min;
            var split = (range / 2) + min;
            var thisChar = relevantRange[currentChar++];

            if (range == 1)
            {
                if (thisChar == 'F')
                {
                    return min;
                }

                return max;
            }

            if (thisChar == 'F')
            {
                max = split;
            }
            else
            {
                min = split+1;
            }
        }
        return 0;
    }

    private int GetColumn(string binaryString)
    {
        var max = 7;
        var min = 0;
        
        var currentChar = 0;
        var relevantRange = binaryString[7..];

        while (currentChar < relevantRange.Length && relevantRange[currentChar] is 'R' or 'L')
        {
            var range = max - min;
            var split = (range / 2) + min;
            var thisChar = relevantRange[currentChar++];

            if (range == 1)
            {
                if (thisChar == 'L')
                {
                    return min;
                }

                return max;
            }

            if (thisChar == 'L')
            {
                max = split;
            }
            else
            {
                min = split+1;
            }
        }

        return 0;

    }

    private int GetSeatId(string binaryString)
    {
        return GetRow(binaryString) * 8 + GetColumn(binaryString);
    }
    protected override long Part1()
    {
        var maxIDFound = 0;
        foreach (var boardingPass in data.RawData)
        {
            var result = GetSeatId(boardingPass);
            if (result > maxIDFound)
            {
                maxIDFound = result;
            }
        }
        return maxIDFound;
        
    }

    protected override long Part2()
    {
        var seatIDs = new List<int>();
        foreach (var boardingPass in data.RawData)
        {
            seatIDs.Add(GetSeatId(boardingPass));
            
        }

        seatIDs.Sort();

        // the first seat ID is 45, so whenever we get a gap between index and seat of >45, we've gone past our missing seat.
        for (var i = 0; i < seatIDs.Count; i++)
        {
            if (seatIDs[i] - i > 45)
            {
                return seatIDs[i] - 1;
            }
        }

        return 0;
    }
}