using System.Collections.Generic;
using System.CommandLine;
using System.CommandLine.Parsing;

namespace aoc;

class Program
{
    static int Main(string[] args)
    {
        // Set up CLI flags
        Option<FileInfo> fileOption = new("--file")
        {
            Description = "Input file containing program"
        };

        RootCommand rootCommand = new("Advent of Code - day 02");
        rootCommand.Options.Add(fileOption);

        // Parse input
        ParseResult parseResult = rootCommand.Parse(args);
        if (parseResult.Errors.Count == 0 && parseResult.GetValue(fileOption) is FileInfo parsedFile)
        {
            // Read in program
            string? program = File.ReadLines(parsedFile.FullName).FirstOrDefault();
            if (program is null)
            {
                return 1;
            }
            Dictionary<Tuple<char,char>, int> distanceMatrix = BuildDistanceMatrix();
            int totalDistance = CalculateTotalDistance(program, distanceMatrix);
            Console.WriteLine(totalDistance);
            return 0;
        }
        else
        {
            return 1;
        }

        // Loop through program, adding up distances starting from red

    }
    static Dictionary<Tuple<char,char>, int> BuildDistanceMatrix()
    {
        Dictionary<Tuple<char,char>, int> distanceMatrix = new Dictionary<Tuple<char,char>, int>();
        // Build distance dictionary
        string lights = "roygbv";
        for (int i = 0; i < lights.Length; i++)
        {
            for (int j = 0; j < lights.Length; j++)
            {
                int distance = j - i;
                if(distance <= 0)
                {
                    distance += lights.Length;
                }
                distanceMatrix.Add(Tuple.Create(lights[i], lights[j]), distance);
            }
        }
        return distanceMatrix;
    }

    static int CalculateTotalDistance(string program, Dictionary<Tuple<char,char>, int> distanceMatrix)
    {
        char current_pos = 'r';
        int totalDistance = 0;
        foreach (char next_pos in program)
        {
            int stepLength = distanceMatrix[Tuple.Create(current_pos, next_pos)];
            totalDistance += stepLength;
            current_pos = next_pos;
        }
        return totalDistance;
    }
}

