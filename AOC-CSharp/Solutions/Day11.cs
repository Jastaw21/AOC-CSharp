namespace _2020.Solutions;

public enum NeigbourDirection
{
    None,
    Down,
    DiagDownLeft,
    Left,
    DiagUpLeft,
    Up,
    DiagUpRight,
    Right,
    DiagDownRight
}

public enum SeatType
{
    Occupied,
    Empty,
    Floor
}

public class Seat
{
    public int Row;
    public int Col;
    public SeatType SeatType;

    public Seat(int row, int col, char seatCode)
    {
        Row = row;
        Col = col;
        SeatType = seatCode switch
        {
            '#' => SeatType.Occupied,
            '.' => SeatType.Floor,
            _ => SeatType.Empty
        };
    }

    public NeigbourDirection IsNeighbourTo(Seat other)
    {
        // on the same line, just work out if left or right
        if (other.Row == Row)
        {
            if (other.Col == Col - 1) return NeigbourDirection.Left;
            if (other.Col == Col + 1) return NeigbourDirection.Right;
            return NeigbourDirection.None;
        }

        // on the same column, just work out if up or down
        if (other.Col == Col)
        {
            if (other.Row == Row - 1) return NeigbourDirection.Up;
            if (other.Row == Row + 1) return NeigbourDirection.Down;
        }

        // not in any of the diag spots
        if (Math.Abs(Row - other.Row) != 1 || Math.Abs(Col - other.Col) != 1)
            return NeigbourDirection.None;

        // one of the left diags
        if (other.Col == Col - 1)
        {
            if (other.Row == Row + 1) return NeigbourDirection.DiagUpLeft;
            return NeigbourDirection.DiagDownLeft;
        }

        // must be a right diag
        if (other.Row == Row + 1) return NeigbourDirection.DiagUpRight;
        return NeigbourDirection.DiagDownRight;
    }

    public int OccupiedNeighbours(List<List<Seat>> seats)
    {
        var numRows = seats.Count;
        var numCols = seats[0].Count;
        var startRow = Math.Max(Row - 1, 0);
        var endRow = Math.Min(numRows, Row + 1);
        var startCol = Math.Max(Col, 0);
        var endCol = Math.Min(numCols, Col + 1);


        var occupiedNeighbourCount = 0;
        for (var row = startRow; row < endRow; row++)
        for (var col = startCol; col < endCol; col++)
        {
            if (Row == row && Col == col) continue; // ignore self

            if (seats[row][col].SeatType == SeatType.Occupied)
                occupiedNeighbourCount++;
        }

        return occupiedNeighbourCount;
    }
}

public class Day11() : Solution("11")
{
    private List<List<Seat>> _seats = [];

    private Seat GetSeat(int row, int col)
    {
        return new Seat(row, col, Data.RawData[row][col]);
    }

    private void WriteSeats()
    {
        foreach (var rowOfSeats in _seats)
        {
            foreach (var seat in rowOfSeats)
            {
                if (seat.SeatType == SeatType.Occupied)
                    Console.Write('#');
                if (seat.SeatType == SeatType.Empty)
                    Console.Write('L');
                else
                    Console.Write('.');
            }
            
            Console.Write('\n');
        }
    }

    private int ChangeSeats()
    {
        int anyChange = 0;
        for (var rowOfSeats = 0; rowOfSeats < Data.Lines(); rowOfSeats++)
        for (var seat = 0; seat < Data.Columns(); seat++)
        {
            var col = _seats[rowOfSeats][seat];
            if (col.SeatType == SeatType.Empty && col.OccupiedNeighbours(seats: _seats) == 0)
            {
                _seats[rowOfSeats][seat].SeatType = SeatType.Occupied;
                anyChange++;
            }

            else if (col.SeatType == SeatType.Occupied && col.OccupiedNeighbours(seats: _seats) >= 4)
            {
                col.SeatType = SeatType.Empty;
                anyChange++;
            }
        }

        return anyChange;
    }

    protected override IAnswer Part1()
    {
        BuildSeatMap();

        var changed = true;
        var iterations = 0;

        while (changed)
        {
            Console.WriteLine($"Iter {iterations +1}");
            WriteSeats();
            changed = ChangeSeats() > 0;
            iterations++;
        }

        var occupiedCount = _seats.SelectMany(row => row).Count(col => col.SeatType == SeatType.Occupied);

        return new Answer<int>(iterations, "Part 1");
    }

    private void BuildSeatMap()
    {
        // build occupation map
        for (var row = 0; row < Data.Lines(); row++)
        {
            List<Seat> seatsInThisRow = [];
            for (var col = 0; col < Data.Columns(); col++)
            {
                seatsInThisRow.Add(GetSeat(row, col));
            }

            _seats.Add(seatsInThisRow);
        }
    }

    protected override IAnswer Part2()
    {
        return base.Part2();
    }
}