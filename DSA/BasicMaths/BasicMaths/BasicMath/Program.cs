namespace BasicMath
{
    public class Program
    {

        int CountDigit(int n)
        {
            /*int count = (int)(Math.Log10(n) +1);
            return count;*/

            int num = n;
            int count = 0;
            while (num > 0)
            {
                int digit = num % 10;
                count ++;
                num = num / 10;
            }
            return count;
        }

        int CountEvenNumber(int n)
        {
            int num = n;
            int count = 0;
            while (num > 0)
            {
                int digit = num % 10;
                if(digit == 0)
                {
                    return 0;
                }
                if(n%digit == 0)
                {
                    count ++;
                }
                num = num / 10;
            }
            return count;
        }

        public int ReverseNumber(int n)
        {

            int num = n;
            int rev = 0;
            while (num > 0)
            {
                int digit = num % 10;
                rev = rev * 10 + digit;
                num /= 10;
            }
            return rev;
        } //Store the rev = rev*10 + digit

        public bool IsPalindrome(int n)
        {
            int num = n;
            int rev = 0;
            while (num > 0)
            {
                int digit = num % 10;
                rev = rev*10 + digit;
                num=num / 10;
            }
            if(rev == n)
            {
                return true;
            }

            return false;
        } //Count of divisors must be two, ie 1 and the number

        public int GCD(int n1, int n2)
        {
            int num1 = n1; 
            int num2 = n2;
            int gcd = 0;
            //This approach is Equclidean formula
            //Solves it in O(Log(phi)(min(n1,n2)))
            while (num1 > 0 && num2 > 0)
            {
                if(num1>num2)
                {
                    num1 = num1 % num2;
                }  
                else
                { 
                    num2 = num2 % num1; 
                }
            }
            if (num1 == 0)
                gcd = num2;
            else
                gcd = num1;
            /*for (int i = 1; i <= Math.Min(num1, num2); i++)
            {
                if(num1%i == 0 && num2%i == 0)
                {
                    gcd = i;
                    
                }
            }*/
            return gcd;
        } 

        public bool IsArmstrong(int n)
        {
            int num = n;
            int sum = 0;
            int cnt = 0;
            while(num > 0)
            {
                cnt++;
                num = num / 10;

            }
            num = n;

            while(num > 0)
            {
                int digit = num%10;
                sum = sum + (int) Math.Pow(digit, cnt);
                num=num / 10;
            }
            if (sum == n)
            {
                return true;
            }


            return false;
        }

        public bool IsPrime(int n)
        {
            int num = n;
            int count = 0;
            if(num > 0)
            {
                for (int i = 1; i <= Math.Sqrt(num); i++)
                {
                    if (num % i == 0)
                    {

                        count++;
                        if (n / i != i)
                            count++;
                    }

                }
                if (count == 2)
                { 
                    return true; 
                }

            }



            return false;
        }
        public void Divisors(int n)
        {
            int num = n;
            Console.WriteLine("The divisors of " + n + " are :");
           List<int> list = new List<int>();
            
            /*for (int i = 1; i <= num; i++)
            {
                if (num % i == 0)
                {
                    Console.Write(i + " ");
                }
            }*/
            //Square root method, solves it in O(sqrt(n)) time complexity
            for (int i = 1; i <= Math.Sqrt(num); i++)
            {
                if (num % i == 0)
                {
                    list.Add(i);
                    /*Console.Write(i + " ");*/
                    if ((n/i) != i)
                    {
                        list.Add((int)n/i);
                       /* Console.Write(n/i + " ");*/
                    }
                }
            }

            list.Sort();
            //Console.WriteLine("The Sorted List elements are " + string.Join(",",list));  //--> One way to print the list elements
            //Print the list elements using foreach
            foreach (var item in list)
            {
                Console.Write(item+ " ");
            }
        }

        static void Main(string[] args)
        {
            Program p = new Program();
            //int ans = p.CountEvenNumber(22406);
            //int ans = p.ReverseNumber(00406);
            //bool ans = p.IsPalindrome(101);
            int res = p.GCD(10,15);
            Console.WriteLine($"The GCD of two numbers is { res}");
            //p.Divisors(15);
            /*bool armstrong = p.IsArmstrong(154);
            Console.WriteLine($"Is Armstrong: {armstrong}");*/
            /*bool ans = p.IsPrime(127);
            Console.WriteLine($"Is Prime {ans}");*/
        }
    }
}
