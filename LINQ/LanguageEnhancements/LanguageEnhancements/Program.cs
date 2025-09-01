namespace LanguageEnhancements
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1. Local variable type inference
            var a = 10;
            var str = "Name";

            //2. Object Initialization methods
            Person p = new Person { Name = "Name1  " };

            //3.Anonymous object 
            var v = new { FirstName = "Name1" };


            //4.Extension Methods
            //We can add any number of methods without extending or modifying the class 
            //Conditions --> it has to be of any return type, public , static and atleast one parameter , and the type of the parameter must be the same type of the class 
            // -->the method has to be a part of the static class (Contains only static members)

            string data = "Confidential data";
            data.Encrypt();



        }

       
    }

    class Person
    {
        public string Name { get; set; }
    }

    static class SimpleEncryptions
    {
        /*public static string Encrypt(this string msg) //add the keyword 'this' in the method parameter to extend
        {
            return "@@#$$##$&*@&%&@^&(*@@&*@(&#)$)";
        }*/

        //By passing the return type of the parameter as Object, we can use the method for any datatypes as Object is the parent class
        public static string Encrypt(this Object msg) //add the keyword 'this' in the method parameter to extend
        {
            return "@@#$$##$&*@&%&@^&(*@@&*@(&#)$)";
        }
    }
          
}
