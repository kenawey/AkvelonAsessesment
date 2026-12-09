namespace AKvelonAsessesment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input =
            "Mary had a little lamb\n" +
            "Little lamb, little lamb\n" +
            "Mary had a little lamb\n" +
            "It's fleece was white as snow";

            FizzBuzzDetector detector = new FizzBuzzDetector();

            FizzBuzzOutput result = detector.GetOverlappings(input);

            Console.WriteLine(result);



        }
    }
}
