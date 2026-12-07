using Utility;

namespace Day2.Services
{
    public class Part1Service
    {
        private static int _result = 0;
        private static int _lastValue = 0;

        /// <summary>
        /// Solves the 1st part of day 2
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static int Solve(string path)
        {
            var inputString = Reader.ReadTextInput(path);

            for (int i = 0; i < inputString.Length; i++)
            {
                switch (inputString[i])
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
    }
}
