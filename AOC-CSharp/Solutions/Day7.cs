namespace _2020.Solutions;
public struct ContainmentRule
{
    public string Colour;
    public int Count;
}
public struct Rule(string bagColour, List<ContainmentRule> containedColours)
{

    public string BagColour = bagColour;
    public List<ContainmentRule> ContainedColours = containedColours;
}

public class LineParser(string toParse)
{
    private string _toParse = toParse;
    private List<string> _tokens = new List<string>();


    private int _currentChar = 0;
    private char PeekChar() => _toParse[_currentChar];
    private char ConsumeChar() => _toParse[_currentChar++];

    private int _currentToken = 0;
    private string PeekToken() => _tokens[_currentToken];
    private string ConsumeToken() => _tokens[_currentToken++];
    public List<string> Tokenise()
    {
        _tokens.Clear();
        List<string> words = [];
        var builtToken = "";
        while (_currentChar < _toParse.Length)
        {
            var character = ConsumeChar();

            // skip punctuation
            if (character is ',' or '.')
            {
                continue;
            }

            if (character is ' ')
            {
                _tokens.Add(builtToken);
                builtToken = "";
            }

            else
            {
                builtToken += character;
            }
        }

        _tokens.Add(builtToken); // catch the last token
        return _tokens;
    }

    public Rule Parse()
    {
        Tokenise();
        var bagColour = "";
        List<ContainmentRule> containedBags = [];
        // first two are colours
        bagColour += ConsumeToken();
        bagColour += " ";
        bagColour += ConsumeToken();
        
        // consume the "bags" and "contain" tokens
        ConsumeToken();
        ConsumeToken();

        // now it might say "no other bags"
        if (PeekToken() == "no")
        {
            return new Rule(bagColour, containedBags);
        }
        
        // now loop the remaining bags.
        while (_currentToken < _tokens.Count)
        {
            ContainmentRule rule;
            var number = int.Parse(ConsumeToken());
            rule.Count = number;
            
            // get the two colour tokens
            var containedColour = "";
            containedColour += ConsumeToken();
            containedColour += " ";
            containedColour += ConsumeToken();
            
            // consume the bag/bags token
            ConsumeToken();
            
            // if theres not another bag, break
            if (_currentToken < _tokens.Count &&
                PeekToken() is not ("0" or "1" or "2" or "3" or "4" or "5" or "6" or "7" or "8" or "9"))
            {
                break;
            }

            rule.Colour = containedColour;
            containedBags.Add(rule);
        }

        return new Rule(bagColour, containedBags);
    }
}

public class Day7() : Solution("7")
{
    private List<string> Containers(string target, List<Rule> rules)
    {
        var containers = rules.FindAll(rule => rule.ContainedColours.Any(cr => cr.Colour == target) );
        if (containers.Count == 0)
        {
            return [];
        }

        List<string> result = [];
       

        foreach (var colour in containers)
        {
            result.Add(colour.BagColour);

            List<string> parent = Containers(colour.BagColour, rules);
            result.AddRange(parent);
        }

        return result;

    }


    private int Containing(string target, List<Rule> rules)
    {
        var rule = rules.FindAll(rule => rule.BagColour == target );
        var contained = rule[0].ContainedColours;
        if (contained.Count == 0)
        {
            return 0;
        }

        int result = 0;

        foreach (var bag in contained)
        {
            result += bag.Count;
            var children = bag.Count * Containing(bag.Colour, rules);

            result += children;

        }

        return result;
    }
    private List<Rule> Rules()
    {
        List<Rule> rules = [];
        foreach (var line in Data.RawData)
        {
            LineParser lp = new LineParser(line);
            Rule result = (lp.Parse());
            rules.Add(result);

        }

        return rules;
    }
    protected override IAnswer Part1()
    {
        var rules = Rules();

        var eventualContainers = Containers("shiny gold", rules)
            .Distinct();
       
      
        return new Answer<int>(eventualContainers.Count(),"Part 1");
    }



    protected override IAnswer Part2()
    {
        var rules = Rules();
        var res =  Containing("shiny gold", rules);
        return new Answer<int>(res,"Part 2");
    }
}