using System;

namespace MasteringExceptionLab
{
    //UI Code
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Performing Division");
            Calculator calc = new Calculator();
            while (true)
            {
                
                Console.WriteLine("Enter First Number");
                if (!int.TryParse(Console.ReadLine(), out int fno))
                {
                    Console.WriteLine("Enter an interger number ");
                    continue;
                }
                Console.WriteLine("Enter Second Number ");
                if (!int.TryParse(Console.ReadLine(), out int sno))
                {
                    Console.WriteLine("Enter an interger number ");
                    continue;
                }
                try
                {
                    int div = calc.Division(fno, sno);
                    Console.WriteLine("Division of two numbers is " + div);
                    Console.WriteLine("-----------------------------------------------------------");
                    Console.WriteLine("Division of first number by Accessing the Array");
                    int divArray = calc.DivisionArray(fno);
                    Console.WriteLine("Division of two numbers is " + divArray);
                }
                catch (DivideByZeroException e)
                {
                    Console.WriteLine(e.Message);
                }
                catch (IndexOutOfRangeException e)
                {

                    Console.WriteLine(e.Message); 
                }
                finally
                {
                    Console.WriteLine("The try-catch block is completed");
                }

                Console.WriteLine("Do you want to continue Y/N");
                string choice = Console.ReadLine();
                if( choice.ToUpper() == "N")
                {
                    return;
                }


            }
            
        }
    }

    //Backend code

    /// <summary>
    /// Used to perform Simple Calculations
    /// </summary>
    class Calculator
    {
        /// <summary>
        /// Used to return the Division of two interger number
        /// </summary>
        /// <param name="fno">First Interger number </param>
        /// <param name="sno">Second Interger number </param>
        /// <returns></returns>
        public int Division(int fno, int sno)
        {
            return fno / sno;
        }

        public int DivisionArray(int fno)
        {
            int[] arr = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.WriteLine("The elements in the Array are :");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();
            Console.WriteLine("Enter the index of the second number from which you wish to divide");
            int sno= Convert.ToInt32(Console.ReadLine());
            int div = fno / arr[sno];
            return div;

        }



    }


}
