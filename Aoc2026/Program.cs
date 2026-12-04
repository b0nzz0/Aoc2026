using Day1.Services;
using System.Diagnostics;
using Utility;
using Utility.Enums;

if (args.Length != 3)
    throw new ArgumentException("Usage: dotnet run -- <day> <mode> <part>");

var dayArgument = args[0];
var modeArgument = args[1];
var partArgument = args[2];

if (!Enum.TryParse<DayEnum>(
        dayArgument,
        ignoreCase: true,
        out var day) ||
    !Enum.IsDefined(day))
{
    throw new ArgumentException(
        $"Invalid day '{dayArgument}'. Expected a value such as Day1 or Day2.",
        nameof(args));
}

if (!Enum.TryParse<ModeEnum>(
        modeArgument,
        ignoreCase: true,
        out var mode) ||
    !Enum.IsDefined(mode))
{
    throw new ArgumentException(
        $"Invalid mode '{modeArgument}'. Expected Test or Real.",
        nameof(args));
}

if (!Enum.TryParse<PartEnum>(
        partArgument,
        ignoreCase: true,
        out var part) ||
    !Enum.IsDefined(part))
{
    throw new ArgumentException(
        $"Invalid part '{partArgument}'. Expected Part1 or Part2.",
        nameof(args));
}

var solutionDirectory = PathUtilities.FindSolutionDirectory(AppContext.BaseDirectory, "Aoc2026.slnx");

var dataPath = PathUtilities.GetDataPath(solutionDirectory, day, mode);

var result = part switch
{
    PartEnum.Part1 => Part1Service.SolvePart1(dataPath),
    PartEnum.Part2 => throw new NotImplementedException(),

    _ => throw new UnreachableException(
        $"Unexpected part value: {part}.")
};

Console.WriteLine(result);
