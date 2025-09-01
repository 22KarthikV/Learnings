namespace DelegatesDemo1
{

    //Since Delegate Is an Absrtact class , we Inherit the Delegate class
    /*class MyDelegate : Delegate
    {
        This cannot be possible as Delegate is a special class, so we cannot extend the Delegate class
    }*/

    //Step 1. Delegate Declaration
    public delegate void MyDelegate(string str);
    internal class Program
    {

        static void Main(string[] args)
        {
            //Direct Method Invocation
            //Greetings("Using Direct Method Invocation");

            //using Delegate
            //We need to know the address of the method and the method signature

            //Delegate d = new Delegate(Greetings()); --> this wont work as Delegate is an abstract class , so we cannot instantiate the Delegate objects

            //Step 2. Instantiate and Initialise
            MyDelegate d = new MyDelegate(Greetings); // Parameter passed here is the address of the method
            //Now Delegate d is holding thr address of the method Greetings

            //We can also have a Instance method (ie not a static method) as the delegate object
            Program program = new Program();// Create the Instance of the class
            //MyDelegate d1 = new MyDelegate(program.Hello);
            
            //Using Subscription we can assign multiple method address to a single delegate object
            d += program.Hello;

            //Step 3. Invocation of the method (Indirectly calling the method) , Usually this would be present in the different module.
            //d.Invoke("Using Indirect Method Invocation");

            //Other way of calling the deleate 
            d("Indirect Method Invocation without using .Invoke() Method");

            //calling the instance method
            /*d1("Indirectly calling the Instance Hello method ");*/

            //Unsubscription of delegates
            d -= Greetings;
            d("Unsubscribed the other Method");
           
           





        }

        static void Greetings(string msg)
        {

        Console.WriteLine("Greetings: "+msg); 
        
        }
        
        void Hello(string msg)
        {

        Console.WriteLine("Hello: "+msg); 
        
        }
    }
}
