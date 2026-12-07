using Utility.Enums;

namespace Utility
{
    public class PathUtilities
    {
        public static string FindSolutionDirectory(
            string startDirectory,
            string solutionFileName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(startDirectory);
            ArgumentException.ThrowIfNullOrWhiteSpace(solutionFileName);

            DirectoryInfo? directory = new(
                Path.GetFullPath(startDirectory));

            while (directory is not null)
            {
                var solutionPath = Path.Combine(
                    directory.FullName,
                    solutionFileName);

                if (File.Exists(solutionPath))
                    return directory.FullName;

                directory = directory.Parent;
            }

            throw new DirectoryNotFoundException(
                $"Could not find '{solutionFileName}' in '{startDirectory}' " +
                "or any of its parent directories.");
        }

        public static string GetDataPath(string solutionDirectory, DayEnum day, ModeEnum mode, FileExtensionEnum extension)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(solutionDirectory);

            return Path.Combine(
                solutionDirectory,
                day.ToString(),
                "Data",
                $"{mode}Data.{extension}");
        }
    }
}
