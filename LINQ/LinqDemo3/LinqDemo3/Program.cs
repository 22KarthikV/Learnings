namespace LinqDemo3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //LINQ expression uses Keywords like select , where , order by , etc
            var query1 = from number in list
                         where number % 2 == 0
                         orderby number descending
                         select number;
            Console.WriteLine("Priting using LINQ expression");
            foreach (var item in query1)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine();


            //LINQ with extension methods using Lambda symbol
            Console.WriteLine("Priting using LINQ Lamda statement");
            var query2 = list.Where(x => x % 2 == 0).OrderByDescending(x => x);
            foreach (var item in query2)
            {
                Console.WriteLine(item);
            }
        }
    }
}
