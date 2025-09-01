using System.Diagnostics;

namespace DelegatesDemo2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Client Dev 1
            //ProcessManager.ShowProcessList();
            Console.WriteLine("Client 1 wants to see all process");
            //Using Lambda to list all process
            ProcessManager.ShowProcessList( p => true);
            Console.WriteLine("----------------------------------------------------");
            //Client Dev 2 , wants to filter the processes that starts with S
            //ProcessManager.ShowProcessList("s");

            Console.WriteLine("----------------------------------------------------");
            //Clinet Dev 3, Wants to filter the process based on the size
            //ProcessManager.ShowProcessList(100 * 1024 * 1024);

            //Instead of the Backend dev making new fuctions for each requirements, client implements their own filter logic, say FilterByName

         
            ProcessManager.ShowProcessList(FilterByName);

            Console.WriteLine("----------------------------------------------------");
            /*ProcessManager.ShowProcessList(FilterByMemSize);*/

            //Anonymous Delegates --> a delegate that holds the address of the anonymous method , ie just the method body.

            /* ProcessManager.ShowProcessList(
                 //we need to also let the compiler know this is an anonymous delegate so we use the keyword delegate and pass the parameter for the delegate
                 delegate (Process p)
                 {
                 //Display all the running processes having memory >50MB
                 return p.WorkingSet64 >= 50 * 1024 * 1024;
                 }
                 );*/


            //---------------------------------------------------------------------------------------
            //lambda - 2 types
            //Lambda Expressions - light weight syntax for anonymous delegate
            /*
             the method body should have only one staement and no language dependent keywords, ie --> return , semi colons  
             */

            Console.WriteLine("Using Lambda to print all process having size >50mb");
            Console.WriteLine("----------------------------------------------------");
            //Lambda expression 1
            ProcessManager.ShowProcessList(
                 
                (Process p) =>  //The parameter can be further simplifies as below , but use ->() brackets when there are more than one parameter
                     //remove all the language dependent keywords, ie --> return , semi colons  
                     //Display all the running processes having memory >50MB
                     p.WorkingSet64 >= 50 * 1024 * 1024
                 
                 );

            Console.WriteLine("----------------------------------------------------");
            //Lambda expression 2
            //remove all the language dependent keywords, ie --> return , semi colons  
            ProcessManager.ShowProcessList(p => p.WorkingSet64 >= 50 * 1024 * 1024 ); //Display all the running processes having memory >50MB



            Console.WriteLine("----------------------------------------------------");
            //Lambda Statements 
            ProcessManager.ShowProcessList(
                //we need to also let the compiler know this is an anonymous delegate so we use the keyword delegate and pass the parameter for the delegate

                //Seperate the delegate parameter and the method body with =>
                delegate (Process p)
                {
                    //Display all the running processes having memory >50MB
                    return p.WorkingSet64 >= 50 * 1024 * 1024;
                }
                );
        }

        //client 2
        public static bool FilterByName(Process p)
        {
            //Display all the running processes starting with a letter
            if (p.ProcessName.StartsWith("s"))
                return true;
            return false;
        }

        //client 3
        /*public static bool FilterByMemSize(Process p) //Parameter has to be of type defined by the delegate 
        {
            //Display all the running processes having memory >50MB
            return p.WorkingSet64 >= 50 * 1024 *1024;
        }*/
    }


    //Backend Developer

    //declaring delegate so as to avoid changing the method each time

    public delegate bool FilterDelegate(Process p); // delegate declaration
    
    class ProcessManager
    {
        public static void ShowProcessList(FilterDelegate filter) // parameter holds the the delegatename object ie the address of the method 
        {
            //Display all the running processes
            foreach (var p in Process.GetProcesses())
            {
                if(filter(p)) // delegate invokation
                Console.WriteLine(p.ProcessName);
            }
        }
    }
}
