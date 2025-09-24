using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Exercise2_MultiThreading.Tests
{
    public class MultiThreadingTests : IDisposable
    {
        private readonly string _testDirectory;
        private readonly string _testInputFile;
        private readonly string _testOutputFile;

        // Initialize the test directory and files
        public MultiThreadingTests()
        {
            _testDirectory = Path.Combine(Path.GetTempPath(), "Exercise2Tests", Guid.NewGuid().ToString());
            Directory.CreateDirectory(_testDirectory);
            _testInputFile = Path.Combine(_testDirectory, "test_input.txt");
            _testOutputFile = Path.Combine(_testDirectory, "test_output.txt");
        }

        // Dispose of the test directory and files
        public void Dispose()
        {
            if (Directory.Exists(_testDirectory))
            {
                Directory.Delete(_testDirectory, true);
            }
        }

        [Fact]
        public async Task ProcessNumbersAsync_ValidInput_ProducesCorrectOutput()
        {
            var inputNumbers = new[] { "2", "4", "6", "8" };
            var expectedOutput = new[] { "4", "16", "36", "64" };
            
            await File.WriteAllLinesAsync(_testInputFile, inputNumbers);

            await Program.ProcessNumbersAsync(_testInputFile, _testOutputFile);

            Assert.True(File.Exists(_testOutputFile));
            var actualOutput = await File.ReadAllLinesAsync(_testOutputFile);
            Assert.Equal(expectedOutput, actualOutput);
        }

        [Fact]
        public async Task ProcessNumbersAsync_LargeNumbers_HandlesCorrectly()
        {
            var inputNumbers = new[] { "10", "100", "123" };
            var expectedOutput = new[] { "100", "10000", "15129" };
            
            await File.WriteAllLinesAsync(_testInputFile, inputNumbers);

            await Program.ProcessNumbersAsync(_testInputFile, _testOutputFile);

            var actualOutput = await File.ReadAllLinesAsync(_testOutputFile);
            Assert.Equal(expectedOutput, actualOutput);
        }

        [Fact]
        public async Task ProcessNumbersAsync_SingleNumber_Works()
        {
            var inputNumbers = new[] { "5" };
            var expectedOutput = new[] { "25" };
            
            await File.WriteAllLinesAsync(_testInputFile, inputNumbers);

            await Program.ProcessNumbersAsync(_testInputFile, _testOutputFile);

            var actualOutput = await File.ReadAllLinesAsync(_testOutputFile);
            Assert.Equal(expectedOutput, actualOutput);
        }

        [Fact]
        public async Task ProcessNumbersAsync_NegativeNumbers_HandlesCorrectly()
        {
            var inputNumbers = new[] { "-3", "-5", "2" };
            var expectedOutput = new[] { "9", "25", "4" };
            
            await File.WriteAllLinesAsync(_testInputFile, inputNumbers);

            await Program.ProcessNumbersAsync(_testInputFile, _testOutputFile);

            var actualOutput = await File.ReadAllLinesAsync(_testOutputFile);
            Assert.Equal(expectedOutput, actualOutput);
        }

        [Fact]
        public async Task ProcessNumbersAsync_EmptyLines_IgnoresEmptyLines()
        {
            var inputNumbers = new[] { "2", "", "4", "  ", "6" };
            var expectedOutput = new[] { "4", "16", "36" };
            
            await File.WriteAllLinesAsync(_testInputFile, inputNumbers);

            await Program.ProcessNumbersAsync(_testInputFile, _testOutputFile);

            var actualOutput = await File.ReadAllLinesAsync(_testOutputFile);
            Assert.Equal(expectedOutput, actualOutput);
        }

        [Fact]
        public async Task ProcessNumbersAsync_FileNotFound_ThrowsFileNotFoundException()
        {
            string nonExistentFile = Path.Combine(_testDirectory, "nonexistent.txt");

            await Assert.ThrowsAsync<FileNotFoundException>(
                () => Program.ProcessNumbersAsync(nonExistentFile, _testOutputFile)
            );
        }

        [Fact]
        public async Task ProcessNumbersAsync_InvalidNumber_ThrowsFormatException()
        {
            var invalidInput = new[] { "2", "abc", "4" };
            await File.WriteAllLinesAsync(_testInputFile, invalidInput);

            var exception = await Assert.ThrowsAsync<FormatException>(
                () => Program.ProcessNumbersAsync(_testInputFile, _testOutputFile)
            );
            Assert.Contains("Invalid number at line 2", exception.Message);
        }

        [Fact]
        public async Task ProcessNumbersAsync_EmptyFile_ThrowsInvalidOperationException()
        {
            await File.WriteAllTextAsync(_testInputFile, "");

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => Program.ProcessNumbersAsync(_testInputFile, _testOutputFile)
            );
        }

        [Fact]
        public async Task ProcessNumbersAsync_OnlyEmptyLines_ThrowsInvalidOperationException()
        {
            var emptyLines = new[] { "", "   ", "\t", "  " };
            await File.WriteAllLinesAsync(_testInputFile, emptyLines);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => Program.ProcessNumbersAsync(_testInputFile, _testOutputFile)
            );
        }

        [Fact]
        public async Task ProcessNumbersAsync_CreatesOutputDirectory_WhenNotExists()
        {
            var nestedOutputFile = Path.Combine(_testDirectory, "nested", "deep", "output.txt");
            var inputNumbers = new[] { "3" };
            await File.WriteAllLinesAsync(_testInputFile, inputNumbers);

            await Program.ProcessNumbersAsync(_testInputFile, nestedOutputFile);

            Assert.True(File.Exists(nestedOutputFile));
            var content = await File.ReadAllTextAsync(nestedOutputFile);
            Assert.Equal("9", content.Trim());
        }

        [Fact]
        public async Task ProcessNumbersAsync_ParallelProcessing_MaintainsOrder()
        {
            //Create a larger set to better test parallel processing
            var inputNumbers = Enumerable.Range(1, 20).Select(i => i.ToString()).ToArray();
            var expectedOutput = Enumerable.Range(1, 20).Select(i => (i * i).ToString()).ToArray();
            
            await File.WriteAllLinesAsync(_testInputFile, inputNumbers);

            await Program.ProcessNumbersAsync(_testInputFile, _testOutputFile);

            var actualOutput = await File.ReadAllLinesAsync(_testOutputFile);
            Assert.Equal(expectedOutput, actualOutput);
        }
    }
}
