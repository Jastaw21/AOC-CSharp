using System.Numerics;

namespace _2020;

public interface IAnswer
{
    public void Print();
}

public class  Answer<T>(T answer, string Part) : IAnswer
    where T : INumber<T> {
    
    public T Value { get; } = answer;
    public string Part { get; } = Part;
    public void Print()
    {
        Console.WriteLine($"{Part} : {Value}");
    }
}


public class Solution
{
    protected Solution(string day_)
    {
        Day = day_;
        Data = new FileReader("Day" + day_);
    }

    public string Day { get; }

    public int DayInt()
    {
        return int.Parse(Day);
    }
    protected FileReader Data { get; }

    protected virtual IAnswer Part1()
    {
        return new Answer<int>(0,"Part1");
    }

    protected virtual IAnswer Part2()
    {
        return new Answer<int>(0,"Part2");
    }

    public void Solve()
    {
        Part1().Print();
        Part2().Print();
    }
}