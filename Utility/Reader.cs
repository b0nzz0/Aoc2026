namespace Utility
{
    public class Reader
    {
        /// <summary>
        /// Reads a CSV input file and tries to parse it to a list of ints
        /// </summary>
        /// <param name="path">The path to the file</param>
        /// <returns>A list of ints</returns>
        /// <exception cref="ArgumentException">Thrown if the path is either null or whitespace or some input wasn't parseable</exception>
        public static List<int> ReadCsvInput(string path)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);

            List<int> result = [];

            using var reader = new StreamReader(path);

            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();

                var isParseable = Int32.TryParse(line, out var value);

                if (!isParseable)
                {
                    throw new ArgumentException("Input was not parseable to int.");
                }

                result.Add(value);
            }

            return result;
        }

        public static string ReadTextInput(string path)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(path);

            string result = string.Empty;

            using var reader = new StreamReader(path);

            while (!reader.EndOfStream)
            {
                var text = reader.ReadLine();

                result += text;
            }

            return result;
        }
    }
}
