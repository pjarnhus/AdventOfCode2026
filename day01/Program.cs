using System;
using System.IO;
using System.CommandLine;
using System.CommandLine.Parsing;
using System.Collections.Generic;

namespace aoc;

class Program
{
    static int Main(string[] args)
    {
        // Define flags for CLI
        Option<FileInfo> fileOption = new("--file")
        {
            Description = "Input file for AoC problem"
        };
        Option<int> count = new("-n")
        {
            Description = "Top N ids to return"
        };

        // Attach flags to CLI
        RootCommand rootCommand = new("Advent of Code - day 01");
        rootCommand.Options.Add(fileOption);
        rootCommand.Options.Add(count);

        // Parse input
        ParseResult parseResult = rootCommand.Parse(args);
        if (parseResult.Errors.Count == 0 && parseResult.GetValue(fileOption) is FileInfo parsedFile && parseResult.GetValue(count) is int topCount)
        {
            // Read file and count ids
            ReadFile(parsedFile, topCount);
            return 0;
        }
        foreach (ParseError parseError in parseResult.Errors)
        {
            Console.Error.WriteLine(parseError.Message);
        }
        return 1;
    }

    static void ReadFile(FileInfo file, int topN)
    {
        // Initialise dictionary for storing id counts
        Dictionary<string, int> idCount = new Dictionary<string, int>();
        foreach (string line in File.ReadLines(file.FullName))
        {
            if(line.Length == 0) continue;
            if(!idCount.ContainsKey(line))
            {
                idCount.Add(line, 1);
            }
            else
            {
                idCount[line]++;
            }
        }

        // Find top three entries
        string[] topEntries = idCount.OrderBy(kv => kv.Value)
            .Take(topN)
            .Select(kv => kv.Key)
            .ToArray();

        // Multiply IDs to get result
        int result = 1;
        foreach (string entry in topEntries)
        {
            // Cast ID to integer
            if (int.TryParse(entry, out int number))
            {
                result = result * number;
            }

        }
        Console.WriteLine(result);

    }
}
