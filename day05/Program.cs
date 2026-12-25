using System.CommandLine;
using System.CommandLine.Parsing;
using System.Collections.Generic;

namespace aoc;


public class Program
{
    static int Main(string[] args)
    {
        Option<FileInfo> fileInfo = new("--file")
        {
            Description="Path to input data"
        };

        Option<int> taskNumber = new("-t")
        {
            Description="Task number to solve"
        };

        RootCommand rootCommand = new("Advent of Code - Day 05");

        rootCommand.Options.Add(fileInfo);
        rootCommand.Options.Add(taskNumber);

        ParseResult parseResult = rootCommand.Parse(args);

        if(parseResult.Errors.Count == 0 && parseResult.GetValue(fileInfo) is FileInfo parsedFile && parseResult.GetValue(taskNumber) is int taskNo)
        {
            // Create array of transformations from input file
            string line = File.ReadAllLines(parsedFile.FullName).First();
            Dictionary<string, ITransformation> operations = line.Split(' ').ToDictionary(op => op, op => TransformationFactory.Create(op[1..^1]));


            // Initialise the visited nodes to a dictionary containing "0" and
            // unprocessed nodes to a HashSet containing "0"
            Dictionary<string, string[]> visitedNodes = new(){
                ["0"] = []
            };
            HashSet<string> unprocessedNodes = new(){
                "0"
            };

            // Keep iterating over unprocessed nodes as long as there are any left
            while(unprocessedNodes.Count > 0)
            {
                string nextNode = unprocessedNodes.First();
                foreach(KeyValuePair<string, ITransformation> op in operations)
                {
                    // If the new node after the transformation does not already exist
                    // in the graph, add it.
                    // Add the node to unprocessed nodes, if the visited node count is
                    // less than three - Task 1 only considers up to three operations
                    string newNode = op.Value.Transformation(nextNode);
                    if(newNode.Length > 4 && taskNo == 2) continue;
                    string[] newPath = visitedNodes[nextNode].Concat([op.Key]).ToArray();
                    if(!visitedNodes.ContainsKey(newNode) || visitedNodes[newNode].Length > newPath.Length)
                    {
                        visitedNodes[newNode] = newPath;
                        if(newPath.Length < 3 || taskNo == 2)
                        {
                            unprocessedNodes.Add(newNode);
                        }
                    }
                }

                unprocessedNodes.Remove(nextNode);
            }
            int sum = 0;
            foreach(KeyValuePair<string, string[]>kv in visitedNodes)
            {
                sum += int.Parse(kv.Key);
            }
            Console.WriteLine(sum);
        }

        return 0;
    }
}

public interface ITransformation
{
    string Transformation(string input);
}

public class Append: ITransformation
{
    private string _appendValue;

    public Append(string digitValue)
    {
        _appendValue = digitValue;
    }

    public string Transformation(string input)
    {
        if(input == "0") return _appendValue;
        return input + _appendValue;
    }
}

public class Multiply: ITransformation
{
    private int _multiplier;

    public Multiply(string multiplier)
    {
        _multiplier = int.Parse(multiplier);
    }

    public string Transformation(string input)
    {
        return (int.Parse(input) * _multiplier).ToString();
    }
}

public class Divide: ITransformation
{
    private int _denominator;

    public Divide(string denominator)
    {
        _denominator = int.Parse(denominator);
    }

    public string Transformation(string input)
    {
        return (int.Parse(input) / _denominator).ToString();
    }
}

public class Replace: ITransformation
{
    private string _before;
    private string _after;

    public Replace(string before, string after)
    {
        _before = before;
        _after = after;
    }

    public string Transformation(string input)
    {
        return input.Replace(_before, _after);
    }
}

public class Oct: ITransformation
{
    public string Transformation(string input)
    {
        return Convert.ToString(int.Parse(input), 8);
    }
}

public class BackSpace: ITransformation
{
    public string Transformation(string input)
    {
        if(input.Length == 1) return "0";
        return input[..^1];
    }
}

public static class TransformationFactory
{
    public static ITransformation Create(string operation)
    {
        switch(operation)
        {
            case "bksp":
                return new BackSpace();
            case "oct":
                return new Oct();
            case string op when op[0] == '*':
                return new Multiply(operation[1..]);
            case string op when op[0] == '/':
                return new Divide(operation[1..]);
            case string op when op.Contains("->"):
                string[] _tmp = operation.Split("->");
                return new Replace(_tmp[0], _tmp[1]);
            default:
                return new Append(operation);
        }
    }
}
