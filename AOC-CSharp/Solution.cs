namespace _2020;

public class Solution
{
    protected Solution(string day_)
    {
        day = day_;
        data = new FileReader("Day" + day_);
    }

    public string day { get; }

    public int dayInt()
    {
        return int.Parse(day);
    }
    protected FileReader data { get; }

    protected virtual long Part1()
    {
        return 0;
    }

    protected virtual long Part2()
    {
        return 0;
    }

    public void Solve()
    {
        Console.WriteLine("Part 1: {0}", Part1());
        Console.WriteLine("Part 2 {0}", Part2());
    }
}