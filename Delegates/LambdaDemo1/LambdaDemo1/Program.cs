namespace LambdaDemo1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 9, 10, 11, 12, 13, 14, 15, };
            //Sum of all numbers
            int SumOfAll = numbers.Sum();
            Console.WriteLine("Sum of all numbers " + SumOfAll);

            //sum of all Even Numbers
            //int SumOfEven = numbers.Where(IsEven).Sum();
            //Console.WriteLine("Sum of all Even numbers " + SumOfEven);

            int SumOfEven = numbers.Where(x => x % 2 == 0 ).Sum();
            Console.WriteLine("Sum of all Even numbers using Lambda Expression " + SumOfEven);

        }

        /*static bool IsEven(int n)
        { 
            return n % 2 == 0;s
        }*/
    }
}
