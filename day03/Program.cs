using System.CommandLine;
using System.CommandLine.Parsing;
using System.Collections.Generic;

class Program
{
    static int Main(string[] args)
    {
        Option<FileInfo> fileOption = new("--file")
        {
            Description = "Input file for project data"
        };

        RootCommand rootCommand = new("Advent of Code - day 03");

        rootCommand.Options.Add(fileOption);

        ParseResult parseResult = rootCommand.Parse(args);
        if(parseResult.Errors.Count == 0 && parseResult.GetValue(fileOption) is FileInfo parsedFile)
        {
            Dictionary<int, int[]> coordinates = BuildCoordinates(parsedFile);
            int squareCount = 0;
            foreach(KeyValuePair<int, int[]> coord in coordinates)
            {
                foreach(int i in coord.Value)
                {
                    foreach(int j in coord.Value)
                    {
                        if(j<=i) continue;
                        int size = j - i;
                        if(!coordinates.ContainsKey(coord.Key+size)) continue;
                        if(coordinates[coord.Key+size].Contains(i) && coordinates[coord.Key+size].Contains(j))
                        {
                            squareCount++;
                        }
                    }
                }
            }
            Console.WriteLine(squareCount);
            return 0;
        }
        else
        {
            return 1;
        }
    }

    static Dictionary<int, int[]> BuildCoordinates(FileInfo file)
    {
        Dictionary<int, int[]> coordinateSet = new Dictionary<int, int[]>();

        int line_no = -1;
        foreach (string line in File.ReadLines(file.FullName))
        {
            line_no++;
            if(line.Length == 0) continue;

            int[] cols = line
                .ToArray()
                .Select((c, i) => (c, i))
                .Where(item => item.Item1 == '#')
                .Select(item => item.Item2)
                .ToArray();
            coordinateSet.Add(line_no, cols);

        }

        return coordinateSet;
    }
}
