namespace CollectionsDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Jagged array 
            int[][] jagged = new int[4][] { new int[]{ 30, 10, 60 } , new int[] { 10, 10,10, 60 } , new int[] { 36,65 } , new int[] { 100 } };

            int i, j;
            for (i = 0; i < jagged.Length; i++)
            {
                for(j = 0; j < jagged[i].Length; j++)
                {
                    Console.Write(jagged[i][j]+ " ");
                }
                Console.WriteLine();
            }
        }
    }
}
