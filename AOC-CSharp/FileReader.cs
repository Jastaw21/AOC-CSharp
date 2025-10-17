namespace _2020;

using System.IO;

public class FileReader
{
    public FileReader(string path)
    {
        Read(path);
    }

    public List<string> RawData { get; } = new List<string>();

    public List<string> GetDataNoBlankRows()
    {
        return RawData.FindAll(t => t != "");
    }

    public List<string> GetDataJoinedBlankRowSep()
    {
        List<string> joinedBlankRowSep = [];

        var joinedLine = "";
        var isFirstLine = true;
        foreach (var line in RawData)
        {
            // we've encountered a blank row, add what we've built so far
            if (line == "")
            {
                joinedBlankRowSep.Add(joinedLine);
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

        joinedBlankRowSep.Add(joinedLine); // need to add the last line to it
        return joinedBlankRowSep;
    }

    public List<long> GetLinesAsLong()
    {
        return RawData.Select(long.Parse).ToList();
    }

    public List<int> GetLinesAsInt()
    {
        return RawData.Select(int.Parse).ToList();

    }


    public int Lines() => RawData.Count;
    public int Columns() => RawData[0].Length;

    private void Read(string path)
    {
        var exePath = AppDomain.CurrentDomain.BaseDirectory;
        var filePath = Path.Combine(exePath, "Inputs", path + ".txt");

        using (var sr = new StreamReader(filePath))
        {
            string line;

            while ((line = sr.ReadLine()) != null)
            {
                RawData.Add(line);
            }
        }
    }
}