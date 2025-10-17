namespace _2020.Solutions;

internal struct RowCol
{ public RowCol(int x, int y)
    {
        this.X = x;
        this.Y = y;
    }

    public int X { get; }
    public int Y { get; set; }
}
public class Day3() : Solution("3")
{
    private int getTreeCount(RowCol stepPlan)
    {
        var lines = data.Lines();
        var columns = data.Columns();

        var stepDown = stepPlan.Y;
        var stepAcross =stepPlan.X;

        var currentLine = 0;
        var currentColumn = 0;

        var trees = 0;
        while (currentLine < lines - 1)
        {
            currentLine += stepDown;
            currentColumn = (currentColumn + stepAcross) % columns;

            var objectHere = data.RawData[currentLine][currentColumn];
            if (objectHere == '#')
            {
                trees++;
            }
        }

        return trees;
    }
    protected override long Part1()
    {
        var rowCol = new RowCol(3, 1);
        return getTreeCount(rowCol);
    }

    protected override long Part2()
    {
        RowCol[] stepPlans =
        {
            new RowCol(1, 1),
            new RowCol(3, 1),
            new RowCol(5, 1),
            new RowCol(7, 1),
            new RowCol(1, 2)
        };

        long answer = 1;

        foreach (var plan in stepPlans)
        {
            var answerBefore = answer;
            var result = getTreeCount(plan);
            answer *= getTreeCount(plan);
        }
        return answer;
    }
}