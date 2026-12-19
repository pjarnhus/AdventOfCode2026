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

            Dictionary<char, int> instructionCount = CountInstructions(program);

            char[] keys = instructionCount.Where(kv => kv.Key != 'r').Select(kv => kv.Key).ToArray();

            Dictionary<Tuple<char,char>, int> distanceMatrix = BuildDistanceMatrix();

            int maxDistance = 0;
            foreach(char[] permutation in Permute(keys))
            {
                int totalDistance = (instructionCount['r'] - 1) * 6;
                char currentPosition = 'r';
                foreach(char nextPosition in permutation)
                {
                    totalDistance += distanceMatrix[Tuple.Create(currentPosition, nextPosition)];
                    totalDistance += (instructionCount[nextPosition] - 1) * 6;
                    currentPosition = nextPosition;
                }
                if(totalDistance > maxDistance) maxDistance = totalDistance;
            }
            Console.WriteLine(maxDistance);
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

    static Dictionary<char,int> CountInstructions(string program)
    {
        Dictionary<char,int> instructionCount = new Dictionary<char, int>();
        foreach (char c in program)
        {
            if(!instructionCount.ContainsKey(c))
            {
                instructionCount.Add(c,1);
            }
            else
            {
                instructionCount[c] += 1;
            }

        }

        // Add the starting r
        if(!instructionCount.ContainsKey('r'))
        {
            instructionCount.Add('r', 1);
        }
        else
        {
            instructionCount['r'] += 1;
        }
        return instructionCount;
    }

    static int Factorial(int m)
    {
        int fac = 1;
        for(int i=1; i <= m; i++) fac *= i;
        return fac;
    }

    static IEnumerable<char[]> Permute(char[] arr)
    {
        Array.Sort(arr);

        int n = arr.Length;
        int total = Factorial(n);

        for(int k=0; k < total; k++)
        {
            yield return (char[])arr.Clone();

            int i = n-2;
            while(i >= 0 && arr[i] >= arr[i+1]) i--;

            if(i < 0) break;

            int j = n - 1;
            while(arr[j] <= arr[i]) j--;

            char tmp = arr[j];
            arr[j] = arr[i];
            arr[i] = tmp;

            int left = i + 1;
            int right = n - 1;
            while(left < right)
            {
                tmp = arr[left];
                arr[left] = arr[right];
                arr[right] = tmp;
                left++;
                right--;
            }

        }
    }
}

