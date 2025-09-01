using System;
using SimpleCalculator_Backend;

namespace SimpleCalculator_UI
{
    class Program
    {
        public static void Main(string[] args)
        {   
            //Program to calculate the Sum of two Numbers
            //declare the variables
            int sum = 0, a = 0, b = 0;
            Console.WriteLine("---------------------Simple Calculator----------------");
            
            //Accept the numbers
            Console.WriteLine("Enter the Two numbers");
            a = Convert.ToInt32(Console.ReadLine());
            b= Convert.ToInt32(Console.ReadLine());

            //creating dependency on the backend by adding a project reference in the solution explorer by right click--> add project reference

            //create the object for the class by giving full address of the class by mentioning the namespace along with class name(Fully Qualified name)
            Calculator obj = new Calculator ();  
            


            //Display the output by calling the method
            Console.WriteLine("The sum of two numbers is "+ obj.FindSum(a,b));
            Console.ReadLine();

        }

    }
}