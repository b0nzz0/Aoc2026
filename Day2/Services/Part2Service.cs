using Utility;

namespace Day2.Services
{
    public class Part2Service
    {
        private static int _result = 0;
        private static int _lastValue = 0;

        /// <summary>
        /// Solves the 2nd part of day 2
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static int Solve(string path)
        {
            var inputString = Reader.ReadTextInput(path);

            var sortedString = RearrangeInputString(inputString);

            for (int i = 0; i < sortedString.Length; i++)
            {
                switch (sortedString[i])
                {
                    case 'r':
                        IncrementResult(0);
                        break;
                    case 'o':
                        IncrementResult(1);
                        break;
                    case 'y':
                        IncrementResult(2);
                        break;
                    case 'g':
                        IncrementResult(3);
                        break;
                    case 'b':
                        IncrementResult(4);
                        break;
                    case 'v':
                        IncrementResult(5);
                        break;
                    default:
                        break;
                }
            }

            return _result;
        }

        private static void IncrementResult(int value)
        {
            if (_lastValue < value)
                _result += value - _lastValue;
            else
                _result += 6 - (_lastValue - value);

            _lastValue = value;
        }

        private static string RearrangeInputString(string inputString)
        {
            var result = string.Empty;

            var r_values = 0;
            var o_values = 0;
            var y_values = 0;
            var g_values = 0;
            var b_values = 0;
            var v_values = 0;

            foreach (var character in inputString)
            {
                switch (character)
                {
                    case 'r':
                        r_values += 1;
                        break;
                    case 'o':
                        o_values += 1;
                        break;
                    case 'y':
                        y_values += 1;
                        break;
                    case 'g':
                        g_values += 1;
                        break;
                    case 'b':
                        b_values += 1;
                        break;
                    case 'v':
                        v_values += 1;
                        break;
                    default:
                        break;
                }
            }

            for (int i = 0; i < r_values; i++)
                result += "r";

            for (int i = 0; i < v_values; i++)
                result += "v";

            for (int i = 0; i < b_values; i++)
                result += "b";

            for (int i = 0; i < g_values; i++)
                result += "g";

            for (int i = 0; i < y_values; i++)
                result += "y";

            for (int i = 0; i < o_values; i++)
                result += "o";

            return result;
        }
    }
}
