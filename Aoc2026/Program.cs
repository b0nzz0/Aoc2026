using System.Diagnostics;
using Utility;
using Utility.Enums;

if (args.Length != 4)
    throw new ArgumentException("Usage: dotnet run -- <day> <mode> <part> <extension>");

var dayArgument = args[0];
var modeArgument = args[1];
var partArgument = args[2];
var extensionArgument = args[3];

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

if (!Enum.TryParse<FileExtensionEnum>(
        extensionArgument,
        ignoreCase: true,
        out var extension) ||
    !Enum.IsDefined(extension))
{
    throw new ArgumentException(
        $"Invalid extension '{extensionArgument}'. Expected a value such as csv or txt.",
        nameof(args));
}

var solutionDirectory = PathUtilities.FindSolutionDirectory(AppContext.BaseDirectory, "Aoc2026.slnx");

var dataPath = PathUtilities.GetDataPath(solutionDirectory, day, mode, extension);

var result = day switch
{
    DayEnum.Day1 => part switch
    {
        PartEnum.Part1 => Day1.Services.Part1Service.Solve(dataPath),
        PartEnum.Part2 => Day1.Services.Part2Service.Solve(dataPath),

        _ => throw new UnreachableException(
            $"Unexpected part value: {part}.")
    },
    DayEnum.Day2 => part switch
    {
        PartEnum.Part1 => Day2.Services.Part1Service.Solve(dataPath),
        PartEnum.Part2 => Day2.Services.Part2Service.Solve(dataPath),

        _ => throw new UnreachableException(
            $"Unexpected part value: {part}.")
    },
    DayEnum.Day3 => throw new NotImplementedException(),
    DayEnum.Day4 => throw new NotImplementedException(),
    DayEnum.Day5 => throw new NotImplementedException(),
    DayEnum.Day6 => throw new NotImplementedException(),
    DayEnum.Day7 => throw new NotImplementedException(),
    DayEnum.Day8 => throw new NotImplementedException(),
    DayEnum.Day9 => throw new NotImplementedException(),
    DayEnum.Day10 => throw new NotImplementedException(),
    DayEnum.Day11 => throw new NotImplementedException(),
    DayEnum.Day12 => throw new NotImplementedException(),
    
    _ => throw new UnreachableException(
        $"Unexpected day value: {part}.")
};

Console.WriteLine(result);
