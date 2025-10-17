namespace _2020.Solutions;

public class Day10() : Solution("10")
{
    protected override long Part1()
    {
        var joltages = data.GetLinesAsInt();
        joltages.Sort();
        var steps = new List<int>();
        var start = 0;
        foreach (var joltage in joltages)
        {
            steps.Add(joltage - start);
            start = joltage;
        }

        var oneStepCount = 0;
        var threeStepCount = 1;

        foreach (var step in steps)
        {
            if (step == 1)
            {
                oneStepCount++;
            }

            if (step == 3)
            {
                threeStepCount++;
            }
        }
      
        return oneStepCount * threeStepCount;
    }

    protected override long Part2()
    {
        return base.Part2();
    }
}