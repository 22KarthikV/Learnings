namespace CollectionsAndGenericsAssessment3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Create a stack object
            Stack<string> stack = new Stack<string>();

            //adding the string to the stack object 
            stack.Push("string1");
            stack.Push("string2");
            stack.Push("string4");
            stack.Push("string5");


            //Insert “string3” between “string2” and “string4”.
            Stack<string> stack2 = new Stack<string>();

            foreach (var item in stack)
            {
                if (item == "string2")
                {
                    stack2.Push("string3");
                }

            }

            stack.Push("string3");


        }
    }
}
