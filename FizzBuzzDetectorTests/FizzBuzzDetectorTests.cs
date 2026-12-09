using AKvelonAsessesment;
using System;
using System.Collections.Generic;
using System.Text;

namespace AkvelonAssessment.Tests
{
  
         public class FizzBuzzDetectorTests
        {
            private readonly FizzBuzzDetector _detector = new FizzBuzzDetector();

            [Fact]
            public void GetOverlappings_TaskExample_ReturnsExpectedOutputAndCount()
            {
                const string input =
                    "Mary had a little lamb\nLittle lamb, little lamb\n" +
                    "Mary had a little lamb\nIt's fleece was white as snow";
                const string expected =
                    "Mary had Fizz little Buzz\nFizz lamb, little Fizz\n" +
                    "Buzz had Fizz little lamb\nFizzBuzz fleece was Fizz as Buzz";

                FizzBuzzOutput result = _detector.GetOverlappings(input);

                Assert.Equal(expected, result.OutputString);
                Assert.Equal(9, result.Count);
            }

            [Fact]
            public void GetOverlappings_FiveWords_ReplacesThirdAndFifth()
            {
                FizzBuzzOutput result = _detector.GetOverlappings("one two three four five");

                Assert.Equal("one two Fizz four Buzz", result.OutputString);
                Assert.Equal(2, result.Count);
            }

            [Fact]
            public void GetOverlappings_FifteenWords_ReplacesFifteenthWithFizzBuzz()
            {
                FizzBuzzOutput result = _detector.GetOverlappings("a b c d e f g h i j k l m n o");

                Assert.Equal(
                    "a b Fizz d Buzz Fizz g h Fizz Buzz k Fizz m n FizzBuzz",
                    result.OutputString);
                Assert.Equal(7, result.Count);
            }

            [Fact]
            public void GetOverlappings_FewerThanThreeWords_ReturnsInputUnchanged()
            {
                FizzBuzzOutput result = _detector.GetOverlappings("hello world");

                Assert.Equal("hello world", result.OutputString);
                Assert.Equal(0, result.Count);
            }

            [Fact]
            public void GetOverlappings_NumbersAreTreatedAsWords()
            {
                FizzBuzzOutput result = _detector.GetOverlappings("1 2 3 4 5 6");

                Assert.Equal("1 2 Fizz 4 Buzz Fizz", result.OutputString);
                Assert.Equal(3, result.Count);
            }

            [Fact]
            public void GetOverlappings_SymbolOnlyTokens_AreSkippedAndNotCounted()
            {
                FizzBuzzOutput result = _detector.GetOverlappings("a - b - c - d - e");

                Assert.Equal("a - b - Fizz - d - Buzz", result.OutputString);
                Assert.Equal(2, result.Count);
            }

            [Fact]
            public void GetOverlappings_OnlySymbols_ReturnsInputUnchanged()
            {
                FizzBuzzOutput result = _detector.GetOverlappings("!!! ??? --- ...");

                Assert.Equal("!!! ??? --- ...", result.OutputString);
                Assert.Equal(0, result.Count);
            }

            [Fact]
            public void GetOverlappings_SurroundingPunctuation_IsPreserved()
            {
                FizzBuzzOutput result = _detector.GetOverlappings("Hello, world! (this) is great.");

                Assert.Equal("Hello, world! (Fizz) is Buzz.", result.OutputString);
                Assert.Equal(2, result.Count);
            }

            [Fact]
            public void GetOverlappings_WordWithApostrophe_CountsAsOneWord()
            {
                FizzBuzzOutput result = _detector.GetOverlappings("It's a fine day");

                Assert.Equal("It's a Fizz day", result.OutputString);
                Assert.Equal(1, result.Count);
            }

            [Fact]
            public void GetOverlappings_MultipleWhitespaceAndTabs_ArePreserved()
            {
                FizzBuzzOutput result = _detector.GetOverlappings("one  two\tthree");

                Assert.Equal("one  two\tFizz", result.OutputString);
                Assert.Equal(1, result.Count);
            }

            [Fact]
            public void GetOverlappings_MinimumLength_IsAccepted()
            {
                FizzBuzzOutput result = _detector.GetOverlappings("a b c d");

                Assert.Equal("a b Fizz d", result.OutputString);
                Assert.Equal(1, result.Count);
            }

            [Fact]
            public void GetOverlappings_MaximumLength_IsAccepted()
            {
                string input = new string('a', 100);

                FizzBuzzOutput result = _detector.GetOverlappings(input);

                Assert.Equal(input, result.OutputString);
                Assert.Equal(0, result.Count);
            }

            [Fact]
            public void GetOverlappings_NullInput_ThrowsArgumentNullException()
            {
                Assert.Throws<ArgumentNullException>(() => _detector.GetOverlappings(null));
            }

            [Theory]
            [InlineData(0)]
            [InlineData(6)]
            [InlineData(101)]
            public void GetOverlappings_LengthOutOfRange_ThrowsArgumentOutOfRangeException(int length)
            {
                string input = new string('a', length);

                Assert.Throws<ArgumentOutOfRangeException>(() => _detector.GetOverlappings(input));
            }
       


    }
}
