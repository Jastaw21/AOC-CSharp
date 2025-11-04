namespace _2020.Solutions;


public class Password
{

    public Password(string password)
    {
        var parts = password.Split(' ');

        // read out the numbers like 12-19, before the first space
        var hyphenLoc = parts[0].IndexOf('-');
        _minCount =int.Parse(parts[0][..hyphenLoc]);
        _maxCount = int.Parse(parts[0][(hyphenLoc + 1)..]);
        
        // get the letter
        _relevantLetter = parts[1][0];

        // the password is just what's left
        _passwordValue = parts[2];

    }

    public bool IsCompliantPartOne()
    {
        var characterCount = 0;
        foreach (var character in _passwordValue)
        {
            if (character == _relevantLetter)
            {
                characterCount++;
            }
            
        }

        return characterCount >= _minCount && characterCount <= _maxCount;
    }

    public bool IsCompliantPartTwo()
    {
        // convert the min and maxCounts to positions -- and dezero index them
        var positionOne = _minCount - 1;
        var positionTwo = _maxCount - 1;

        var posOneOk = _passwordValue[positionOne] == _relevantLetter;
        var posTwoOk = _passwordValue[positionTwo] == _relevantLetter;

        return posOneOk ^ posTwoOk;

    }

    private readonly int _minCount;
    private readonly int _maxCount;
    private readonly char _relevantLetter;
    private readonly string _passwordValue;
}


public class Day2() : Solution("2")
{
    protected override IAnswer Part1()
    {
        var validCount = 0;
        foreach (var password in Data.RawData)
        {
            var pw = new Password(password);
            if (pw.IsCompliantPartOne())
            {
                validCount++;
            }
        }
        return new Answer<int>(validCount,"Part 1");
    }

    protected override IAnswer Part2()
    {
        var validCount = 0;
        foreach (var password in Data.RawData)
        {
            var pw = new Password(password);
            if (pw.IsCompliantPartTwo())
            {
                validCount++;
            }
        }
        return new Answer<int>(validCount,"Part 2");;
    }
}