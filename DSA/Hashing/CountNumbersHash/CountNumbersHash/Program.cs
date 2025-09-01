namespace CountNumbersHash
{
    public class Program
    {
        
        

        static void Main(string[] args)
        {
            Console.WriteLine("Enter the size of the array");
            int n;
            n = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter the array elements");
            int[] arr = new int[n] ;
            for(int i = 0; i < n; i++)
            {
                arr[i]= Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("Enter the max size of number to be searched");
            int maxSize = Convert.ToInt32(Console.ReadLine());

            //PreCompute
            int[] Hash = new int[maxSize+1];
            for (int i = 0; i < maxSize+1; i++)
            {
                Hash[i] = 0;
            }

            for (int i = 0; i < n; i++)
            {
                Hash[arr[i]] += 1;
            }

            Console.WriteLine("The hash array is");
            for (int i = 0; i < Hash.Length; i++)
            {
                Console.Write(Hash[i] + " ");
            }

            Console.WriteLine("Enter the numbers of which u need the count");
            while (maxSize > 0)
            {
                int number = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("The count is "+ Hash[number]);
                maxSize--;
            }



            

        }
    }
}
