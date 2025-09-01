using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicMaths.Console
{
    public class ExtractDigits
    {

        public void Digits(int n)
        {
            int num = n;
            while (num > 0)
            {
                int digit = num % 10; //Exracts the last digit of the number
                System.Console.WriteLine(digit + " ");
                int newNum = num / 10;

            }

        }

        public static void main(string[] args)
        {
            ExtractDigits d = new ExtractDigits();
            d.Digits(2675);
        }

    }
}
