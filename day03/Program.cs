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
            int gridSize = File.ReadAllLines(parsedFile.FullName).Length;
            Dictionary<int, int[]> coordinates = BuildCoordinates(parsedFile);
            int squareCount = CountSquares(coordinates, gridSize);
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
            if(cols.Length > 0) coordinateSet.Add(line_no, cols);

        }

        return coordinateSet;
    }

    static int CountSquares(Dictionary<int, int[]> coordinates, int gridSize)
    {
            int squareCount = 0;
            // Go through row by row and explore potential top-left corners of squares
            foreach(KeyValuePair<int, int[]> coord in coordinates)
            {
                int y = coord.Key;
                // Go through each corner point in the row
                foreach(int x in coord.Value)
                {
                    // Loop through each row lower than the top-left corner row
                    // If the distance from the top-left corner to the row is larger
                    // than the value of x, the left-most corner cannot fit within the
                    // grid
                    foreach(KeyValuePair<int, int[]> nextCoord in coordinates)
                    {
                        if(nextCoord.Key < y) continue; // right-most corner is higher than top-most
                        if(x < nextCoord.Key -y) continue; //left-most corner is outside of grid
                        foreach(int xp in nextCoord.Value)
                        {
                            if(xp <= x) continue;
                            // Utilising that the value array is sorted in ascending order
                            if(nextCoord.Key + xp - x >= gridSize) break; // bottom-most corner outside of grid
                            if(
                                    !coordinates.ContainsKey(nextCoord.Key + xp - x)
                                    || !coordinates.ContainsKey(y + xp - x)
                                    ) continue; // The y-values for the remaining two corners are not present
                            // Checking the x-coordinate portion of the remaining two
                            // corners exist
                            if(!coordinates[nextCoord.Key + xp - x].Contains(xp - (nextCoord.Key - y))) continue;
                            if(!coordinates[y + xp - x].Contains(x - (nextCoord.Key - y))) continue;
                            squareCount++;
                        }

                    }

                }
            }
            return squareCount;

    }
}
