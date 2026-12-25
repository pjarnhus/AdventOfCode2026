using System.CommandLine;
using System.CommandLine.Parsing;
using System.Collections.Generic;

namespace aoc;

class Program
{
    static int Main(string[] args)
    {
        Option<FileInfo> fileOption = new("--file")
        {
            Description="Path to data file"
        };
        Option<int> taskNumber = new("-t")
        {
            Description="Task number to solve (1 or 2)"
        };

        RootCommand rootCommand = new("Advent of Code - Day 04");
        rootCommand.Options.Add(fileOption);
        rootCommand.Options.Add(taskNumber);

        ParseResult parseResult = rootCommand.Parse(args);
        if(parseResult.Errors.Count == 0 && parseResult.GetValue(fileOption) is FileInfo parsedFile && parseResult.GetValue(taskNumber) is int taskNo)
        {
            if(taskNo == 1)
            {
                int totalInstructions = 0;
                foreach(string line in File.ReadAllLines(parsedFile.FullName))
                {
                    string pattern = MinimalPattern(line);
                    totalInstructions += pattern.Length;
                }
                Console.WriteLine(totalInstructions);
                return 0;
            }
            if(taskNo == 2)
            {
                string barCode = "";
                foreach(string line in File.ReadAllLines(parsedFile.FullName))
                {
                    barCode += line;
                }
                string pattern = MinimalPattern(barCode);
                Console.WriteLine("{0} -> {1}", barCode, pattern);
                Console.WriteLine(pattern.Length);
                return 0;
            }
            return 1;
        }
        return 1;
    }
    static string MinimalPattern(string program)
    {
        HashSet<char> uniqueCharacters = new HashSet<char>();
        foreach(char c in program)
        {
            if (c == '?') continue;
            uniqueCharacters.Add(c);
        }

        // When there are no defined characters in the program, just return any valid
        // character
        if(uniqueCharacters.Count == 0) return "r";

        // If there is only one defined character, this is the whole pattern.
        // Simply return that value
        if(uniqueCharacters.Count == 1) return uniqueCharacters.First().ToString();

        for(int n=uniqueCharacters.Count; n < program.Length; n++)
        {
            // For each candidate pattern length we loop over the entire program and
            // check that the pattern will only ever resolve to one character
            bool foundSolution = true;
            HashSet<char>[] pattern = Enumerable.Range(0, n).Select(_ => new HashSet<char>()).ToArray();
            for(int i=0; i < program.Length; i++)
            {
                if(program[i] == '?') continue;
                pattern[i%n].Add(program[i]);
                if(pattern[i%n].Count > 1)
                {
                    foundSolution = false;
                    break;
                }

            }
            if(foundSolution)
            {
                string stringReturnString = "";
                foreach(HashSet<char> candidate in pattern)
                {
                    if(candidate.Count == 0) stringReturnString += "r";
                    if(candidate.Count == 1) stringReturnString += candidate.First();
                }
                return stringReturnString;
            }
        }

        return program;
    }
}
