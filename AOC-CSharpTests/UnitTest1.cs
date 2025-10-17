using _2020;
using _2020.Solutions;
using NUnit.Framework;


[TestFixture]
public class Tests
{
    
    [Test]
    public void Tokenisation()
    {
        var lp = new LineParser("striped white bags contain 4 drab silver bags.");
        var result = lp.Tokenise();
        Assert.That(result.Count, Is.EqualTo(8));
    }

    [Test]
    public void ParsingOneContainedBag()
    {
        var lp = new LineParser("striped white bags contain 4 drab silver bags.");
        var result = lp.Parse();
        
        Assert.That(result.BagColour, Is.EqualTo("striped white"));
        Assert.That(result.ContainedColours.Count, Is.EqualTo(1));
    }

    [Test]
    public void ParsingNoContainedBags()
    {
        var lp = new LineParser("drab silver bags contain no other bags.");
        var result = lp.Parse();
        
        Assert.That(result.BagColour, Is.EqualTo("drab silver"));
        Assert.That(result.ContainedColours.Count, Is.EqualTo(0));
    }

    [Test]
    public void ParsingMultipleContainedBags()
    {  
        var lp = new LineParser("muted gold bags contain 1 wavy red bag, 3 mirrored violet bags, 5 bright gold bags, 5 plaid white bags.");
        var result = lp.Parse();
        
        Assert.That(result.ContainedColours.Count,Is.EqualTo(4));
        
    }
    
}

[TestFixture]
public class HelperTests
{
    [Test]
    public void SummingPair()
    {
        List<int> candidates = [1, 2, 3, 4, 5, 6];
        var target = 11;

        var result = Helpers.GetPairThatSum(candidates, target);
        Assert.That(result,Contains.Item(5));
        Assert.That(result,Contains.Item(6));
        
        var result2 = Helpers.GetPairThatSum(candidates, 9);
        Assert.That(result2,Contains.Item(3));
        Assert.That(result2,Contains.Item(6));
        
        
    }
}