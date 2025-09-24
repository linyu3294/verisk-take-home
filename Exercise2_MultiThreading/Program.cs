using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Exercise2_MultiThreading
{
    public class Program
    {
        static async Task<int> Main(string[] args)
        {
            if (args.Length != 2)
            {
                Console.WriteLine("Error: Please provide exactly two arguments.");
                return 1;
            }

            string inputFile = args[0];
            string outputFile = args[1];

            try
            {
                await ProcessNumbersAsync(inputFile, outputFile);
                Console.WriteLine($"Successfully processed {inputFile} -> {outputFile}");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return 1;
            }
        }

        public static async Task ProcessNumbersAsync(string inputFile, string outputFile)
        {
            ValidateInputFile(inputFile);
            
            var numbers = await ReadAndParseNumbersAsync(inputFile);
            var squaredNumbers = await ProcessNumbersInParallelAsync(numbers);
            
            await WriteResultsAsync(outputFile, squaredNumbers);
        }

        private static void ValidateInputFile(string inputFile)
        {
            if (!File.Exists(inputFile))
            {
                throw new FileNotFoundException($"Input file not found: {inputFile}");
            }
        }

        private static async Task<int[]> ReadAndParseNumbersAsync(string inputFile)
        {
            string[] lines = await File.ReadAllLinesAsync(inputFile);
            return ParseNumbersFromLines(lines);
        }

        private static int[] ParseNumbersFromLines(string[] lines)
        {
            var numbers = lines
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select((line, index) =>
                {
                    if (!int.TryParse(line.Trim(), out int number))
                    {
                        throw new FormatException($"Invalid number at line {index + 1}: '{line}'");
                    }
                    return number;
                })
                .ToArray();

            if (numbers.Length == 0)
            {
                throw new InvalidOperationException("No valid numbers found in input file");
            }
            return numbers;
        }

        private static async Task<int[]> ProcessNumbersInParallelAsync(int[] numbers)
        {
            var tasks = numbers.Select(async number =>
            {
                await Task.Yield(); // Allow other tasks to run
                return await Task.Run(() => SquareNumber(number));
            });

            return await Task.WhenAll(tasks);
        }

        private static async Task WriteResultsAsync(string outputFile, int[] results)
        {
            EnsureOutputDirectoryExists(outputFile);
            
            var outputLines = results.Select(n => n.ToString()).ToArray();
            await File.WriteAllLinesAsync(outputFile, outputLines);
        }

        private static void EnsureOutputDirectoryExists(string outputFile)
        {
            string? outputDir = Path.GetDirectoryName(outputFile);
            if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }
        }

        private static int SquareNumber(int number)
        {
            // Small delay to demonstrate parallel processing
            Thread.Sleep(10); 
            return number * number;
        }
    }
}
