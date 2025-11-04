namespace _2020.Solutions;

public class Day6() : Solution("6")
{
    protected override IAnswer Part1()
    {
        var groups = Data.GetDataJoinedBlankRowSep();

        var sum = 0;
        foreach (var group in groups)
        {
            List<char> seenCharacters = [];
            foreach (var character in group)
            {
                if (character != ' ' && !seenCharacters.Contains(character))
                {
                    seenCharacters.Add(character);
                }
                
            }

            sum += seenCharacters.Count;
        }
        return new Answer<int>(sum,"Part 1");
    }

    protected override IAnswer Part2()
    {
        var groups = Data.GetDataJoinedBlankRowSep();

        var sum = 0;
        foreach (var group in groups)
        {
            var numRespondees = 1;
            Dictionary<char, int> characterCount = [];
            // get the number of people, and the seen responses
            foreach (var character in group)
            {
                if (character == ' ')
                {
                    numRespondees++;
                }
                else
                {
                    if (!characterCount.TryAdd(character, 1))
                    {
                        characterCount[character]++;
                    }
                }
                
            }

            // now check the number of letters where everyone answered
            foreach (var seenCharacters in characterCount)
            {
                if (seenCharacters.Value == numRespondees)
                {
                    sum++; // this letter had everyone respond
                }
            }
        }
        return new Answer<int>(sum,"Part 2");
    }
}