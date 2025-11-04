namespace _2020.Solutions;

internal class PassportChecker
{
    private Dictionary<string, Func<string, bool>> _dispatcher = new();

    public PassportChecker()
    {
        _dispatcher.Add("byr", byrOK);
        _dispatcher.Add("iyr", iyrOK);
        _dispatcher.Add("eyr", eyrOK);
        _dispatcher.Add("hgt", hgtOK);
        _dispatcher.Add("hcl", hclOK);
        _dispatcher.Add("ecl", eclOK);
        _dispatcher.Add("pid", pidOK);
        _dispatcher.Add("cid", s => true ); // skip cid, always valid
    }

    public bool AllOk(Dictionary<string, string> pp)
    {
        return pp.Keys.All(key => _dispatcher[key](pp[key]));
    }

    private bool byrOK(string byr)
    {
        var value = int.Parse(byr);
        return byr.Length == 4 && value >= 1920 && value <= 2002;
    }

    private bool iyrOK(string iyr)
    {
        var value = int.Parse(iyr);
        return iyr.Length == 4 && value >= 2010 && value <= 2020;
    }

    private bool eyrOK(string eyr)
    {
        var value = int.Parse(eyr);
        return eyr.Length == 4 && value >= 2020 && value <= 2030;
    }

    private bool hgtOK(string hgt)
    {
        var length = hgt.Length;
        var startOfUnit = length - 2;

        if (length < 0)
        {
            return false;
        }

        var unit = hgt.Substring(startOfUnit, 2);
        if (unit != "cm" & unit != "in")
        {
            return false;
        }

        if (unit == "cm")
        {
            var value = hgt[..startOfUnit];
            var parsedValue = int.Parse(value);

            return (parsedValue >= 150 && parsedValue <= 193);
        }

        if (unit == "in")
        {
            var value = hgt[..startOfUnit];
            var parsedValue = int.Parse(value);

            return (parsedValue >= 59 && parsedValue <= 76);
        }

        return false;
    }

    private bool hclOK(string hcl)
    {
        if (hcl.Length != 7)
        {
            return false;
        }

        if (hcl[0] != '#')
        {
            return false;
        }

        var colourValue = hcl[1..];

        foreach (var character in colourValue)
        {
            var isNum = character >= '0' && character <= '9';
            var isAF = character >= 'a' && character <= 'f';

            if (!isAF && !isNum)
            {
                return false;
            }
        }

        return true;
    }

    private bool eclOK(string ecl)
    {
        return ecl is "amb" or "blu" or "brn" or "gry" or "grn" or "hzl" or "oth";
    }

    private bool pidOK(string pid)
    {
        if (pid.Length != 9)
        {
            return false;
        }

        foreach (var character in pid)
        {
            if (character is < '0' or > '9')
            {
                return false;
            }
        }

        return true;
    }
}

internal readonly struct Passport
{
    public Passport(List<string> setFields)
    {
        _passportDetails = new Dictionary<string, string>();

        foreach (var key in RequiredFields)
        {
            _passportDetails[key] = setFields.Contains(key) ? "SET" : "NULL";
        }
    }

    public Passport(List<string> setFields, List<string> values)
    {
        _passportDetails = new Dictionary<string, string>();

        foreach (var key in RequiredFields)
        {
            _passportDetails[key] = setFields.Contains(key) ? "SET" : "NULL";
        }

        for (var i = 0; i < setFields.Count; i++)
        {
            var field = setFields[i];
            var value = values[i];
            _passportDetails[field] = value;
        }
    }

    public bool ContainsRequiredFields()
    {
        foreach (var requiredField in RequiredFields)
        {
            if (!_passportDetails.ContainsKey(requiredField))
            {
                return false;
            }

            if (_passportDetails[requiredField] == "NULL")
            {
                return false;
            }
        }

        return true;
    }

    public bool DataIsCorrect()
    {
        // we're missing one or more fields - break now
        if (!ContainsRequiredFields())
        {
            return false;
        }

        var pc = new PassportChecker();
        return pc.AllOk(_passportDetails);
    }

    private static readonly string[] RequiredFields =
        ["byr", "iyr", "eyr", "hgt", "hcl", "ecl", "pid"];

    public readonly Dictionary<string, string> _passportDetails;
}

internal class Parser(string toParse)
{
    public Passport ParsePassport()
    {
        Passport passport;
        List<string> keys = [];
        List<string> values = [];

        var builtToken = "";
        while (!IsEof())
        {
            // we start in key mode, turn it off when we hit ':', and back on when ' '
            // in key mode, consume three (all are three long)
            if (_isKey)
            {
                for (var i = 0; i < 3; i++)
                {
                    builtToken += Consume();
                }

                // this will be ':', consume it, push the token and reset the toggle
                Consume();
                keys.Add(builtToken);
                builtToken = ""; //reset the token
                _isKey = false;
            }

            // we've already consumed a key
            else
            {
                // hit a space, reset and continue
                if (Peek() == ' ')
                {
                    Consume();
                    values.Add(builtToken);
                    builtToken = ""; // discard the value
                    _isKey = true;
                }

                else
                {
                    builtToken += Consume();
                }
            }
        }

        values.Add(builtToken); // catch the last value
        passport = new Passport(keys,values);
        return passport;
    }

    private int _currentIndex;
    private char Peek() => toParse[_currentIndex];
    private char Consume() => toParse[_currentIndex++];
    private bool IsEof() => _currentIndex == toParse.Length;

    private bool _isKey = true;
}

public class Day4() : Solution("4")
{
    protected override IAnswer Part1()
    {
        var passports = GetPassports();

        var validPassports = 0;
        foreach (var passport in passports)
        {
            var np = new Parser(passport);
            var pp = np.ParsePassport();
            var isValid = pp.ContainsRequiredFields();

            if (isValid)
            {
                validPassports++;
            }
        }

        return new Answer<int>(validPassports,"Part 1");
    }

    private List<string> GetPassports()
    {
        List<string> passports = [];

        var joinedLine = "";
        var isFirstLine = true;
        foreach (var line in Data.RawData)
        {
            // we've encountered a blank row, add what we've built so far
            if (line == "")
            {
                passports.Add(joinedLine);
                joinedLine = ""; // reset the line
                isFirstLine = true;
                continue;
            }

            // add the new line with a space to our list of lines
            if (!isFirstLine)
            {
                joinedLine += " ";
            }

            joinedLine += line;
            isFirstLine = false;
        }

        passports.Add(joinedLine); // need to add the last line to it
        return passports;
    }

    protected override IAnswer Part2()
    {
        var passports = GetPassports();
        var validPassports = 0;
        foreach (var passport in passports)
        {
            var np = new Parser(passport);
            var pp = np.ParsePassport();
            var isValid = pp.DataIsCorrect();

            if (isValid)
            {
                validPassports++;
            }
        }

        return new Answer<int>(validPassports,"Part 2");
    }
}