using Utility;

namespace Day1.Services
{
    public class Part1Service
    {
        /// <summary>
        /// Solves the 1st part of day 1
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static int SolvePart1(string path)
        {
            var input = CsvReader.ReadCsvInput(path);

            var sortedInput = input
                .GroupBy(i => i)
                .OrderByDescending(g => g.Count());

            var firstNumber = sortedInput
                .Select(g => g.Key)
                .First();

            var secondNumber = sortedInput
                .Select(g => g.Key)
                .Skip(1)
                .First();

            var thirdNumber = sortedInput
                .Select(g => g.Key)
                .Skip(2)
                .First();

            return firstNumber * secondNumber * thirdNumber;
        }
    }
}
