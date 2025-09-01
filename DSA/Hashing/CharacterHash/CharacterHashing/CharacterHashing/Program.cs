namespace CharacterHashing
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the string characters");
            string s = Console.ReadLine();
            
            

           
            int[] CharHash = new int [256]; //For the entire ASCII range
            //int[] CharHash = new int [26]; --> for alphabets in general  for lower case


            //Assign the hash array as 0
            for (int i = 0; i < CharHash.Length; i++)
            {
                CharHash[i] = 0;
            }
            /*Console.WriteLine("The char hash array is ");
            for (int i = 0; i < CharHash.Length; i++)
            {
                Console.Write(CharHash[i]+ " ");
            }*/
            Console.WriteLine();
            Console.WriteLine("Enter the size of query");
            int q = Convert.ToInt32(Console.ReadLine());

            //Pre Compute
            for (int i = 0;i < s.Length;i++)
            {
                CharHash[s[i]] += 1;
                //CharHash[s[i] - 'a'] ++;  --> for the aphabet index    (index of the alphabets are acessed by 'alphabet' - 'a') for lowercase

            }
            Console.WriteLine("The char hash array is ");
            for (int i = 0; i < CharHash.Length; i++)
            {
                //if(CharHash[i] > 0)
                {

                    Console.Write(CharHash[i]+ " ");
                }
            }
            Console.WriteLine();

            while (q>0)
            {
                Console.WriteLine("Enter the alphabet whos count you want to see");
                char alpha = Convert.ToChar(Console.ReadLine());
                Console.WriteLine("The count of the "+alpha+ " is "+ CharHash[alpha]);
                //Console.WriteLine("The count of the "+alpha+ " is "+ CharHash[alpha - 'a']);  --> for lowercase
                q--;
            }






            
        }
    }
}
