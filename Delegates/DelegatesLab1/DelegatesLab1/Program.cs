namespace DelegatesLab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("String Operations");
            Console.WriteLine("-------------------------");

            Console.WriteLine("Calling the methods directly ");
            StringOperation obj = new StringOperation();
            string upper = obj.Uppercase("hello");
            string lower = obj.Lowercase("HELLO");
            string reverse = obj.Reverse("Malayalams");


            Console.WriteLine(upper);
            Console.WriteLine(lower);
            Console.WriteLine(reverse);

            Console.WriteLine("-------------------------");
            Console.WriteLine("Calling the methods indirectly using delegates ");

            //Instantiating the delegate
            StringModifier str = new StringModifier(obj.Uppercase);
            Console.WriteLine(str("using delegate to Uppercase"));//Invoking the delegate
            StringModifier str1 = new StringModifier(obj.Lowercase);
            Console.WriteLine(str1("Using Delegate To Lowercase"));
            StringModifier str2 = new StringModifier(obj.Reverse);
            Console.WriteLine(str2("Reverse me"));
        }
    }

    //Defining a Delegate
    public delegate string StringModifier(string s);
    class StringOperation
    {
        public string Uppercase(string msg)
        {
            return msg.ToUpper();
        }

        public string Lowercase(string msg)
        {
            return msg.ToLower();
        }

        public string Reverse(string msg)
        {
            char[] array = msg.ToCharArray();
            Array.Reverse(array);
           
            return new string (array);
        }
    }
}
