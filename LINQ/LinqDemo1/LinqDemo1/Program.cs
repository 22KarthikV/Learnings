namespace LinqDemo1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, 4,5,6,7,8,9,10 };
            
            //Select all even numbers into another array and display
          /*  List<int> evens = new List<int>();
            foreach (int item in numbers)
            {
                if(item%2==0)
                {
                    evens.Add(item);
                }
            }*/
            //LINQ query
/*            var evens = from number in numbers
                        where number % 2 == 0
                        select number;*/

            var evens = numbers.Where(n=>n%2 == 0).Select(n=>n);
            foreach (var item in evens)
            {
                Console.WriteLine(item);
            }


            //LINQ to in memory objects
            //tables : numbers
            //col : number
            //Sql : select number from numbers where number mod 2 = 0

           
        }
    }
}
